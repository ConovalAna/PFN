import matplotlib.pyplot as plt
import numpy as np

def monte_carlo_pi_visual(n_points=1000):
    # Generăm puncte aleatoare în pătrat [-1,1]x[-1,1]
    x = np.random.uniform(-1, 1, n_points)
    y = np.random.uniform(-1, 1, n_points)

    # Calculăm distanța față de origine pentru fiecare punct
    dist = np.sqrt(x**2 + y**2)

    # Punctele din interiorul cercului (dist <= 1)
    inside = dist <= 1

    # Aproximarea lui pi
    pi_approx = 4 * np.sum(inside) / n_points
    print(f"Aproximare π după {n_points} puncte: {pi_approx}")

    # Plotăm punctele
    plt.figure(figsize=(11,6))
    plt.scatter(x[inside], y[inside], color='red', s=0.5, label='În interiorul cercului')
    plt.scatter(x[~inside], y[~inside], color='blue', s=0.5, label='În exteriorul cercului')

    # Cercul
    circle = plt.Circle((0, 0), 1, color='green', fill=False, linewidth=2)
    plt.gca().add_artist(circle)

    plt.title("Metoda Monte Carlo pentru aproximarea lui π")
    plt.xlabel("x")
    plt.ylabel("y")
    plt.legend()
    plt.axis('equal')

    plt.axis('equal')

    # Adăugăm text cu valoarea calculată pentru pi în colțul dreapta sus al graficului
    plt.text(1.05, 1, f'Aproximare π = {pi_approx:.6f}', fontsize=12, color='black', verticalalignment='top')


    plt.show()

monte_carlo_pi_visual(50_000)
