import csv
import matplotlib.pyplot as plt

CSV_PATH = "rate_limit_metrics.csv"
OUTPUT_IMAGE = "rate_limit_plot.png"
GRAYSCALE = False  # Зміни на True для суто чорно-білого варіанта

# Налаштування шрифту під стандарти оформлення тез
plt.rcParams["font.family"] = "Times New Roman"
plt.rcParams["font.size"] = 12

seconds = []
actual_rps = []
predicted_rps = []
adaptive_limit = []

with open(CSV_PATH, mode="r", encoding="utf-8") as f:
    reader = csv.DictReader(f)
    for idx, row in enumerate(reader):
        seconds.append(idx)
        actual_rps.append(float(row["actual_rps"]))
        predicted_rps.append(float(row["predicted_rps"]))
        adaptive_limit.append(float(row["adaptive_limit"]))

# Палітра: кольорова або чорно-біла
colors = (
    {"actual": "#555555", "pred": "#000000", "limit": "#000000"}
    if GRAYSCALE
    else {"actual": "#1f77b4", "pred": "#ff7f0e", "limit": "#d62728"}
)

fig, ax = plt.subplots(figsize=(8, 4.5), dpi=300)

ax.plot(
    seconds, actual_rps,
    label="Фактичний трафік (Actual RPS)",
    color=colors["actual"], linestyle="-", linewidth=1.6, alpha=0.85
)
ax.plot(
    seconds, predicted_rps,
    label="Прогноз МНК (Predicted RPS)",
    color=colors["pred"], linestyle="--", linewidth=1.6
)
ax.step(
    seconds, adaptive_limit, where="post",
    label="Адаптивний ліміт (Adaptive Limit)",
    color=colors["limit"], linestyle="-.", linewidth=2.0
)

ax.set_xlabel("Час експерименту, с")
ax.set_ylabel("Інтенсивність запитів, RPS")
ax.set_title("Динаміка адаптивного обмеження частоти запитів")
ax.grid(True, linestyle=":", alpha=0.6)
ax.legend(loc="upper left", frameon=True)

plt.tight_layout()
plt.savefig(OUTPUT_IMAGE, dpi=300)
plt.show()