import numpy as np

v = np.array([2, 3], dtype=float)
print("Original Vector:", v)

# Scaling
sx = 2
sy = 2
scaling_matrix = np.array(
    [
        [sx, 0],
        [0, sy],
    ]
)
scaled_vector = scaling_matrix @ v
print("\nScaled Vector:", scaled_vector)

# Rotation
angle = 90
theta = np.radians(angle)
rotation_matrix = np.array(
    [
        [np.cos(theta), -np.sin(theta)],
        [np.sin(theta), np.cos(theta)],
    ]
)
rotated_vector = rotation_matrix @ v
print("\nRotated Vector:", np.round(rotated_vector, 2))

# Reflection about the x-axis
reflection_matrix = np.array(
    [
        [1, 0],
        [0, -1],
    ]
)
reflected_vector = reflection_matrix @ v
print("\nReflected Vector:", reflected_vector)
