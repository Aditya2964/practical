import math

import matplotlib.pyplot as plt


def dot_product(v1, v2):
    return sum(a * b for a, b in zip(v1, v2))


def magnitude(vector):
    return math.sqrt(sum(value**2 for value in vector))


def angle_between(v1, v2):
    mag1 = magnitude(v1)
    mag2 = magnitude(v2)
    if mag1 == 0 or mag2 == 0:
        return None

    cosine = dot_product(v1, v2) / (mag1 * mag2)
    cosine = max(-1, min(1, cosine))
    return math.degrees(math.acos(cosine))


def plot_vectors(v1, v2):
    plt.figure(figsize=(6, 6))
    plt.quiver(
        0,
        0,
        v1[0],
        v1[1],
        angles="xy",
        scale_units="xy",
        scale=1,
        color="blue",
        label="Vector 1",
    )
    plt.quiver(
        0,
        0,
        v2[0],
        v2[1],
        angles="xy",
        scale_units="xy",
        scale=1,
        color="red",
        label="Vector 2",
    )

    limit = max(abs(value) for value in (*v1, *v2)) + 2
    plt.xlim(-limit, limit)
    plt.ylim(-limit, limit)
    plt.grid(True)
    plt.axhline(0, color="black")
    plt.axvline(0, color="black")
    plt.legend()
    plt.title("Vector Plot")
    plt.xlabel("X-axis")
    plt.ylabel("Y-axis")
    plt.show()


print("Enter Vector 1 (2D)")
v1 = [float(input("x1: ")), float(input("y1: "))]

print("\nEnter Vector 2 (2D)")
v2 = [float(input("x2: ")), float(input("y2: "))]

print("\nResults")
print("Dot Product =", dot_product(v1, v2))
print("Magnitude of Vector 1 =", round(magnitude(v1), 3))
print("Magnitude of Vector 2 =", round(magnitude(v2), 3))

angle = angle_between(v1, v2)
if angle is not None:
    print("Angle Between Vectors =", round(angle, 2), "degrees")
else:
    print("Angle cannot be calculated for a zero vector.")

plot_vectors(v1, v2)
