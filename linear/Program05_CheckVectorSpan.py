import numpy as np


def check_span(vectors, target):
    coefficient_matrix = np.array(vectors, dtype=float).T
    target_vector = np.array(target, dtype=float)

    if coefficient_matrix.shape[0] != target_vector.size:
        raise ValueError("Vectors and target must have the same dimension.")

    rank_matrix = np.linalg.matrix_rank(coefficient_matrix)
    augmented_matrix = np.column_stack((coefficient_matrix, target_vector))
    rank_augmented = np.linalg.matrix_rank(augmented_matrix)

    print("Coefficient Matrix A:")
    print(coefficient_matrix)
    print("\nTarget Vector b:")
    print(target_vector)

    if rank_matrix == rank_augmented:
        print("\nThe vector belongs to the span.")
    else:
        print("\nThe vector does not belong to the span.")


vectors = [
    [1, 0, 1],
    [0, 1, 1],
]
target = [2, 3, 5]

check_span(vectors, target)
