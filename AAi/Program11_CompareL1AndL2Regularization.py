import tensorflow as tf
from tensorflow.keras.layers import Dense
from tensorflow.keras.models import Sequential
from tensorflow.keras.regularizers import l1, l2

X = [[0, 0], [0, 1], [1, 0], [1, 1]]
y = [0, 1, 1, 0]

model_l1 = Sequential(
    [
        Dense(4, activation="relu", input_shape=(2,), kernel_regularizer=l1(0.01)),
        Dense(1, activation="sigmoid"),
    ]
)
model_l1.compile(
    optimizer="adam",
    loss="binary_crossentropy",
    metrics=["accuracy"],
)
model_l1.fit(X, y, epochs=100, verbose=0)
loss1, acc1 = model_l1.evaluate(X, y, verbose=0)

model_l2 = Sequential(
    [
        Dense(4, activation="relu", input_shape=(2,), kernel_regularizer=l2(0.01)),
        Dense(1, activation="sigmoid"),
    ]
)
model_l2.compile(
    optimizer="adam",
    loss="binary_crossentropy",
    metrics=["accuracy"],
)
model_l2.fit(X, y, epochs=100, verbose=0)
loss2, acc2 = model_l2.evaluate(X, y, verbose=0)

print("L1 Accuracy:", round(acc1 * 100, 2), "%")
print("L2 Accuracy:", round(acc2 * 100, 2), "%")
