import numpy as np

a = np.array(list(map(float, input("Enter vector A: ").split())))
b = np.array(list(map(float, input("Enter vector B: ").split())))

if len(a) != len(b):
    print("Error: Both vectors must have the same dimension.")
else:
    dot_product = np.dot(a, b)

    print("\nVector A:", a)
    print("Vector B:", b)
    print("Dot Product:", dot_product)

    if np.isclose(dot_product, 0):
        print("The vectors are ORTHOGONAL.")
    else:
        print("The vectors are NOT ORTHOGONAL.")

    magnitude_b_squared = np.dot(b, b)
    if np.isclose(magnitude_b_squared, 0):
        print("Projection cannot be calculated because B is a zero vector.")
    else:
        projection = (dot_product / magnitude_b_squared) * b
        print("Projection of A onto B:", projection)
