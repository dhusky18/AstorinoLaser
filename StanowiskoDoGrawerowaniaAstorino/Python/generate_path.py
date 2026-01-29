import cv2
import numpy as np
import csv
import sys
import matplotlib.pyplot as plt
from matplotlib.widgets import Slider


# =========================================================
# 1. FUNKCJE PRZETWARZANIA GEOMETRYCZNEGO
# =========================================================

def thin_image_zhang_suen(img):
    """Algorytm szkieletyzacji Zhang-Suen."""
    s = (img // 255).astype(np.uint8)
    while True:
        changed_in_loop = False
        for step in [1, 2]:
            n2 = np.roll(s, 1, axis=0)
            n3 = np.roll(n2, -1, axis=1)
            n4 = np.roll(s, -1, axis=1)
            n5 = np.roll(n4, -1, axis=0)
            n6 = np.roll(s, -1, axis=0)
            n7 = np.roll(n6, 1, axis=1)
            n8 = np.roll(s, 1, axis=1)
            n9 = np.roll(n8, 1, axis=0)
            b = n2 + n3 + n4 + n5 + n6 + n7 + n8 + n9
            a = ((n2 == 0) & (n3 == 1)).astype(np.uint8) + ((n3 == 0) & (n4 == 1)) + \
                ((n4 == 0) & (n5 == 1)) + ((n5 == 0) & (n6 == 1)) + \
                ((n6 == 0) & (n7 == 1)) + ((n7 == 0) & (n8 == 1)) + \
                ((n8 == 0) & (n9 == 1)) + ((n9 == 0) & (n2 == 1))
            if step == 1:
                cond = (s == 1) & (b >= 2) & (b <= 6) & (a == 1) & (n2 * n4 * n6 == 0) & (n4 * n6 * n8 == 0)
            else:
                cond = (s == 1) & (b >= 2) & (b <= 6) & (a == 1) & (n2 * n4 * n8 == 0) & (n2 * n6 * n8 == 0)
            if not np.any(cond):
                if step == 2 and not changed_in_loop: return (s * 255).astype(np.uint8)
                continue
            s[cond] = 0
            changed_in_loop = True


def resample_path(points, step, tol=1e-6):

    if len(points) < 2:
        return points

    points = np.asarray(points, dtype=float)
    result = [points[0]]

    for i in range(1, len(points)):
        current = result[-1]
        target = points[i]
        dist = np.linalg.norm(target - current)

        # Jeśli dystans jest wystarczająco duży, dodajemy punkt
        if dist >= step - tol:
            # Jeśli dystans > step, możemy dodać kilka punktów
            if dist > step + tol:
                n = int(dist // step)
                for j in range(1, n + 1):
                    t = (j * step) / dist
                    new_point = current + (target - current) * t
                    result.append(new_point)
            else:
                result.append(target)

    # Zawsze dodaj ostatni punkt oryginalnej ścieżki
    if not np.allclose(result[-1], points[-1], atol=tol):
        result.append(points[-1].copy())

    return np.array(result)


def extract_paths_from_skeleton(skeleton, min_length=15, close_dist_threshold=2):
    """Ekstrakcja łańcuchów pikseli ze szkieletu."""
    white_pixels = set(zip(*np.where(skeleton > 0)[::-1]))
    paths = []
    while white_pixels:
        curr = next(iter(white_pixels))
        current_path = [curr]
        white_pixels.remove(curr)
        for direction in [1, -1]:
            while True:
                cx, cy = current_path[-1] if direction == 1 else current_path[0]
                found = False
                for dx, dy in [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (-1, 1), (1, -1), (1, 1)]:
                    neighbor = (cx + dx, cy + dy)
                    if neighbor in white_pixels:
                        if direction == 1:
                            current_path.append(neighbor)
                        else:
                            current_path.insert(0, neighbor)
                        white_pixels.remove(neighbor)
                        found = True
                        break
                if not found: break
        if len(current_path) >= min_length:
            start_p, end_p = np.array(current_path[0]), np.array(current_path[-1])
            if np.linalg.norm(start_p - end_p) < close_dist_threshold:
                current_path.append(current_path[0])
            paths.append(np.array(current_path))
    return paths


def optimize_contour_order(raw_chains):
    """Algorytm Nearest Neighbor z optymalizacją kierunku (Flip)."""
    if not raw_chains: return []
    unvisited = raw_chains[:]
    optimized = []
    current_pos = np.array([0.0, 0.0])
    while unvisited:
        best_dist, best_idx, should_flip = float('inf'), -1, False
        for i, chain in enumerate(unvisited):
            d_start = np.linalg.norm(current_pos - chain[0])
            d_end = np.linalg.norm(current_pos - chain[-1])
            if d_start < best_dist: best_dist, best_idx, should_flip = d_start, i, False
            if d_end < best_dist: best_dist, best_idx, should_flip = d_end, i, True
        chosen = unvisited.pop(best_idx)
        if should_flip: chosen = chosen[::-1]
        optimized.append(chosen)
        current_pos = optimized[-1][-1]
    return optimized


# =========================================================
# 2. PRZYGOTOWANIE DANYCH I INTERFEJS
# =========================================================

if len(sys.argv) < 2:
    print("Użycie: python skrypt.py sciezka_do_obrazu.png")
    sys.exit(1)

IMG_PATH = sys.argv[1]
TARGET_SIZE = 2000
PT_DIST = 0.1
JUMP_DIST = 0.2
WORKSPACE_SIZE = 200.0  # Obszar roboczy 200x200mm

SCALE = WORKSPACE_SIZE / TARGET_SIZE  # Docelowo 0.1 zgodnie z deklarowaną rozdzielczością robota

img_src = cv2.imread(IMG_PATH)
if img_src is None:
    print(f"Błąd: Nie można otworzyć pliku {IMG_PATH}")
    sys.exit(1)

img_res = cv2.resize(img_src, (TARGET_SIZE, TARGET_SIZE))
lab = cv2.cvtColor(img_res, cv2.COLOR_BGR2LAB)
L_ch, A_ch, B_ch = cv2.split(lab)

grad = cv2.normalize(cv2.magnitude(cv2.Sobel(L_ch, cv2.CV_32F, 1, 0), cv2.Sobel(L_ch, cv2.CV_32F, 0, 1)) +
                     cv2.magnitude(cv2.Sobel(A_ch, cv2.CV_32F, 1, 0), cv2.Sobel(A_ch, cv2.CV_32F, 0, 1)) +
                     cv2.magnitude(cv2.Sobel(B_ch, cv2.CV_32F, 1, 0), cv2.Sobel(B_ch, cv2.CV_32F, 0, 1)),
                     None, 0, 255, cv2.NORM_MINMAX).astype(np.uint8)

fig_sl, ax_sl = plt.subplots(figsize=(7, 7))
fig_sl.canvas.manager.set_window_title('Krok 1: Dobór binaryzacji krawędzi')
plt.subplots_adjust(bottom=0.2)
im_disp = ax_sl.imshow(grad, cmap='gray')
ax_sl.set_title("Dostosuj próg i zamknij okno, aby kontynuować")
slider_ax = plt.axes([0.2, 0.05, 0.6, 0.03])
slider = Slider(slider_ax, 'Próg', 0, 255, valinit=128, valfmt='%0.0f')


def update(val):
    _, b_tmp = cv2.threshold(grad, slider.val, 255, cv2.THRESH_BINARY)
    im_disp.set_data(b_tmp)
    fig_sl.canvas.draw_idle()


slider.on_changed(update)
plt.show()

# =========================================================
# 3. GENEROWANIE TRAJEKTORII
# =========================================================

chosen_thresh = slider.val
_, binary = cv2.threshold(grad, chosen_thresh, 255, cv2.THRESH_BINARY)
skeleton = thin_image_zhang_suen(binary)
raw_chains = extract_paths_from_skeleton(skeleton)

scaled_chains = []
for c in raw_chains:
    pts = c.astype(float)
    pts[:, 0] *= SCALE
    pts[:, 1] *= -SCALE
    scaled_chains.append(pts)

optimized_chains = optimize_contour_order(scaled_chains)

path_final = []
current_pos = np.array([0.0, 0.0])

for chain in optimized_chains:
    pts = resample_path(chain, PT_DIST)
    if len(pts) < 2: continue

    # Przejazd jałowy (2)
    jump_pts = resample_path(np.array([current_pos, pts[0]]), JUMP_DIST)
    for p in jump_pts[1:-1]:
        path_final.append([p[0], p[1], 2])

    # Start konturu (3)
    path_final.append([pts[0][0], pts[0][1], 3])

    # Praca (1)
    if len(pts) > 2:
        for p in pts[1:-1]:
            path_final.append([p[0], p[1], 1])

    # Koniec konturu (4)
    path_final.append([pts[-1][0], pts[-1][1], 4])

    current_pos = pts[-1]

with open("points.csv", "w", newline="") as f:
    writer = csv.writer(f)
    writer.writerows(path_final)

# Blok podsumowania w konsoli
print("-" * 40)
print(f"PROCES ZAKOŃCZONY POMYŚLNIE")
print(f"Liczba konturów: {len(optimized_chains)}")
print(f"Całkowita liczba punktów w trajektorii: {len(path_final)}")
print(f"Dane zapisano do: points.csv")
print("-" * 40)

# =========================================================
# 4. FINALNA WIZUALIZACJA
# =========================================================

fig_res, ax_res = plt.subplots(figsize=(10, 10))
fig_res.canvas.manager.set_window_title('Podgląd Trajektorii Produkcyjnej')

x = [p[0] for p in path_final]
y = [p[1] for p in path_final]
t = [p[2] for p in path_final]

for i in range(len(path_final) - 1):
    color = "blue" if t[i + 1] == 2 else "red"
    ax_res.plot([x[i], x[i + 1]], [y[i], y[i + 1]], color=color, lw=1, alpha=0.6)

ax_res.set_aspect('equal')
ax_res.set_title("Wizualizacja ścieżki: Niebieski = Przejazd jałowy, Czerwony = Praca lasera")
ax_res.grid(True, linestyle='--', alpha=0.5)
plt.show()