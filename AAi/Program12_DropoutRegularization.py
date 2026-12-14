import tensorflow as tf
from tensorflow.keras.layers import Dense, Dropout
from tensorflow.keras.models import Sequential

X = [[0, 0], [0, 1], [1, 0], [1, 1]]
y = [0, 1, 1, 0]

model1 = Sequential(
    [
        Dense(8, activation="relu", input_shape=(2,)),
        Dense(1, activation="sigmoid"),
    ]
)
model1.compile(
    optimizer="adam",
    loss="binary_crossentropy",
    metrics=["accuracy"],
)
model1.fit(X, y, epochs=100, verbose=0)
loss1, acc1 = model1.evaluate(X, y, verbose=0)

model2 = Sequential(
    [
        Dense(8, activation="relu", input_shape=(2,)),
        Dropout(0.5),
        Dense(1, activation="sigmoid"),
    ]
)
model2.compile(
    optimizer="adam",
    loss="binary_crossentropy",
    metrics=["accuracy"],
)
model2.fit(X, y, epochs=100, verbose=0)
loss2, acc2 = model2.evaluate(X, y, verbose=0)

print("Without Dropout Accuracy:", round(acc1 * 100, 2), "%")
print("With Dropout Accuracy:", round(acc2 * 100, 2), "%")
