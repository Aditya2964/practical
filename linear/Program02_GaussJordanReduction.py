import numpy as np

# Augmented matrix
A = np.array(
    [
        [2, 1, 5],
        [1, -1, 1],
    ],
    dtype=float,
)

rows, cols = A.shape
coefficient_columns = cols - 1

# Gauss-Jordan elimination with partial pivoting
for i in range(rows):
    pivot_row = i + np.argmax(np.abs(A[i:, i]))
    if np.isclose(A[pivot_row, i], 0):
        raise ValueError("The system does not have a unique solution.")

    A[[i, pivot_row]] = A[[pivot_row, i]]
    A[i] = A[i] / A[i, i]

    for j in range(rows):
        if i != j:
            A[j] = A[j] - A[j, i] * A[i]

print("Reduced Row Echelon Form:")
print(A)

print("\nSolution:")
for i in range(rows):
    print(f"x{i + 1} = {A[i, coefficient_columns]}")
