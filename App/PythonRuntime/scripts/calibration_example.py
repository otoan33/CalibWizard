"""
pythonnet経由でC#から呼び出すサンプルスクリプト。
numpy/scipyを使った計算をここに実装していく想定。
"""

import numpy as np


def solve_offset(measured_points: list[list[float]], target_points: list[list[float]]) -> list[float]:
    """
    測定点群と目標点群から、最小二乗法でオフセット（並進）を求める簡単な例。

    measured_points, target_points: それぞれ [[x, y, z], ...] のリスト
    戻り値: [dx, dy, dz]
    """
    measured = np.asarray(measured_points, dtype=float)
    target = np.asarray(target_points, dtype=float)

    offset = np.mean(target - measured, axis=0)
    return offset.tolist()
