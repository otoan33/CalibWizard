"""結果確認画面に表示する図を作成して保存する。"""

import matplotlib

matplotlib.use("Agg")  # ウィンドウを出さず、画像ファイルに書き出す

import numpy as np
from matplotlib.figure import Figure

matplotlib.rcParams["font.family"] = "Meiryo"  # 日本語表示用


def save_result_figure(save_path: str) -> None:
    """仮の図（ダミーデータ）をsave_pathに保存する。"""
    angle = np.linspace(-180, 180, 181)
    error = 0.05 * np.sin(np.radians(angle))

    figure = Figure(figsize=(8, 3), dpi=120, layout="tight")
    axes = figure.add_subplot()
    axes.plot(angle, error)
    axes.set_title("測定結果（仮データ）")
    axes.set_xlabel("角度 [deg]")
    axes.set_ylabel("誤差 [mm]")
    axes.grid(True)
    figure.savefig(save_path)
