import numpy as np


def sigmoid(x):
    return 1 / (1 + np.exp(-x))


def sigmoid_derivative(x):
    return x * (1 - x)


X = np.array([[0, 0], [0, 1], [1, 0], [1, 1]])
y = np.array([[0], [1], [1], [0]])

np.random.seed(42)

W1 = np.random.uniform(-1, 1, (2, 2))
b1 = np.zeros((1, 2))
W2 = np.random.uniform(-1, 1, (2, 1))
b2 = np.zeros((1, 1))

learning_rate = 0.5
epochs = 10000

for epoch in range(epochs):
    z1 = np.dot(X, W1) + b1
    a1 = sigmoid(z1)
    z2 = np.dot(a1, W2) + b2
    a2 = sigmoid(z2)

    error = y - a2
    delta2 = error * sigmoid_derivative(a2)
    error_hidden = np.dot(delta2, W2.T)
    delta1 = error_hidden * sigmoid_derivative(a1)

    W2 += learning_rate * np.dot(a1.T, delta2)
    b2 += learning_rate * np.sum(delta2, axis=0, keepdims=True)
    W1 += learning_rate * np.dot(X.T, delta1)
    b1 += learning_rate * np.sum(delta1, axis=0, keepdims=True)

    if epoch % 1000 == 0:
        loss = np.mean((y - a2) ** 2)
        print(f"Epoch {epoch}, Loss = {loss:.6f}")

print("\nFinal Predictions:")
predictions = sigmoid(np.dot(sigmoid(np.dot(X, W1) + b1), W2) + b2)

for i in range(len(X)):
    print(
        f"Input: {X[i]}  "
        f"Target: {y[i][0]}  "
        f"Prediction: {predictions[i][0]:.4f}  "
        f"Class: {int(predictions[i][0] >= 0.5)}"
    )

print("\nFinal Weights:")
print("W1 =\n", W1)
print("W2 =\n", W2)
