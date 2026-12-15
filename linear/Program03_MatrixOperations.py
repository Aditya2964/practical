import numpy as np

# Input matrices
A = np.array([[1, 2], [3, 4]])
B = np.array([[5, 6], [7, 8]])

print("Matrix A:")
print(A)
print("\nMatrix B:")
print(B)

print("\n1. Matrix Addition (A + B):")
print(A + B)

print("\n2. Matrix Multiplication (A @ B):")
print(np.dot(A, B))

print("\n3. Transpose of Matrix A:")
print(A.T)

print("\n4. Determinant of Matrix A:")
print(np.linalg.det(A))

print("\n5. Inverse of Matrix A:")
print(np.linalg.inv(A))
