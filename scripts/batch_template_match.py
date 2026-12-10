#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
批量模板匹配脚本（与 C# 端 OpenCvSharp 的 MatchTemplate 思路一致）。

用途：
    对一个图片目录里的所有 jpg/png/bmp 做模板匹配，统计每张图命中的目标数量、
    最高相似度，保存画框结果图，并把汇总写入 CSV。可作为视觉检测的离线批处理工具，
    也用于在没有工业相机时验证算法。

依赖：
    pip install -r requirements.txt

示例：
    python batch_template_match.py \
        --input  ./images \
        --template ./template.png \
        --output ./annotated \
        --threshold 0.6 \
        --roi 100,80,400,300 \
        --csv result.csv

说明：
    --roi 格式为 x,y,w,h；不传或宽高为 0 表示在整幅图上搜索。
    匹配方法使用 TM_CCOEFF_NORMED（归一化相关系数），得分越接近 1 越相似。
    同一目标周围的多个重叠峰值通过“清零邻域”做简单非极大值抑制。
"""

import argparse
import csv
import os
import sys

import cv2
import numpy as np


IMAGE_EXTS = (".jpg", ".jpeg", ".png", ".bmp")


def parse_roi(text):
    """把 'x,y,w,h' 解析成整数元组；空或非法时返回 None（整图）。"""
    if not text:
        return None
    parts = [p.strip() for p in text.split(",")]
    if len(parts) != 4:
        raise ValueError("--roi 必须是 x,y,w,h 四个数，例如 100,80,400,300")
    x, y, w, h = (int(p) for p in parts)
    if w <= 0 or h <= 0:
        return None
    return x, y, w, h


def clamp_roi(roi, img_w, img_h):
    """把 ROI 裁剪范围限制在图片边界内。"""
    x, y, w, h = roi
    x1 = max(x, 0)
    y1 = max(y, 0)
    x2 = min(x + w, img_w)
    y2 = min(y + h, img_h)
    if x2 <= x1 or y2 <= y1:
        return None
    return x1, y1, x2 - x1, y2 - y1


def match_one(image_path, template_gray, threshold, roi):
    """处理单张图片，返回 (标注图, 命中框列表, 最高相似度)。"""
    img = cv2.imread(image_path, cv2.IMREAD_COLOR)
    if img is None:
        raise IOError("图片读取失败：%s" % image_path)

    img_h, img_w = img.shape[:2]
    offset_x = offset_y = 0
    search = img

    if roi is not None:
        clamped = clamp_roi(roi, img_w, img_h)
        if clamped is not None:
            x, y, w, h = clamped
            search = img[y:y + h, x:x + w]
            offset_x, offset_y = x, y

    gray = cv2.cvtColor(search, cv2.COLOR_BGR2GRAY)
    tpl_h, tpl_w = template_gray.shape[:2]

    if tpl_w > gray.shape[1] or tpl_h > gray.shape[0]:
        raise ValueError("模板图比搜索区域大，请缩小模板或调整 ROI")

    # 归一化相关系数匹配，结果矩阵每个位置是一个相似度得分
    score_map = cv2.matchTemplate(gray, template_gray, cv2.TM_CCOEFF_NORMED)

    boxes = []
    work = score_map.copy()
    suppress_w = max(1, tpl_w // 2)
    suppress_h = max(1, tpl_h // 2)
    best_score = 0.0

    while True:
        _, max_val, _, max_loc = cv2.minMaxLoc(work)
        if max_val < threshold:
            break

        best_score = max(best_score, float(max_val))
        mx, my = max_loc
        box = (mx + offset_x, my + offset_y, tpl_w, tpl_h)
        boxes.append((box, float(max_val)))

        # 抑制当前峰值周围约一个模板大小的区域，避免重复框选同一目标
        x1 = max(mx - suppress_w, 0)
        y1 = max(my - suppress_h, 0)
        x2 = min(mx + suppress_w, work.shape[1])
        y2 = min(my + suppress_h, work.shape[0])
        cv2.rectangle(work, (x1, y1), (x2, y2), 0, -1)

    annotated = img.copy()
    for index, ((x, y, w, h), score) in enumerate(boxes, start=1):
        cv2.rectangle(annotated, (x, y), (x + w, y + h), (0, 255, 0), 2)
        cv2.putText(
            annotated, str(index), (x, max(y - 5, 12)),
            cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 255, 0), 2
        )

    return annotated, boxes, best_score


def main():
    parser = argparse.ArgumentParser(description="批量模板匹配脚本")
    parser.add_argument("--input", required=True, help="待检测图片目录")
    parser.add_argument("--template", required=True, help="模板图片路径")
    parser.add_argument("--output", default="annotated", help="标注结果输出目录")
    parser.add_argument("--threshold", type=float, default=0.6, help="相似度阈值 0~1，默认 0.6")
    parser.add_argument("--roi", default="", help="感兴趣区域 x,y,w,h；不传为整图")
    parser.add_argument("--csv", default="match_result.csv", help="汇总 CSV 输出路径")
    args = parser.parse_args()

    if not os.path.isdir(args.input):
        print("输入目录不存在：%s" % args.input, file=sys.stderr)
        return 1
    if not os.path.isfile(args.template):
        print("模板图不存在：%s" % args.template, file=sys.stderr)
        return 1
    if not (0.0 < args.threshold <= 1.0):
        print("阈值必须在 0~1 之间", file=sys.stderr)
        return 1

    roi = parse_roi(args.roi)
    os.makedirs(args.output, exist_ok=True)

    template = cv2.imread(args.template, cv2.IMREAD_GRAYSCALE)
    if template is None:
        print("模板图读取失败：%s" % args.template, file=sys.stderr)
        return 1

    files = sorted(
        f for f in os.listdir(args.input)
        if f.lower().endswith(IMAGE_EXTS)
    )

    rows = []
    for name in files:
        path = os.path.join(args.input, name)
        try:
            annotated, boxes, best = match_one(path, template, args.threshold, roi)
            out_name = os.path.splitext(name)[0] + "_match.png"
            out_path = os.path.join(args.output, out_name)
            cv2.imwrite(out_path, annotated)

            rows.append({
                "image": name,
                "count": len(boxes),
                "best_score": "%.4f" % best,
                "result": "OK" if boxes else "NG",
                "annotated": out_path,
            })
            print("%s -> 命中 %d 处，最高相似度 %.3f" % (name, len(boxes), best))
        except Exception as ex:  # 单张失败不影响整批
            rows.append({
                "image": name, "count": 0, "best_score": "",
                "result": "ERROR", "annotated": "",
            })
            print("%s 处理失败：%s" % (name, ex), file=sys.stderr)

    with open(args.csv, "w", newline="", encoding="utf-8-sig") as f:
        writer = csv.DictWriter(
            f, fieldnames=["image", "count", "best_score", "result", "annotated"]
        )
        writer.writeheader()
        writer.writerows(rows)

    print("完成：共 %d 张，结果图在 %s，汇总在 %s" %
          (len(rows), args.output, args.csv))
    return 0


if __name__ == "__main__":
    sys.exit(main())
