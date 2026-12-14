import tensorflow as tf
from tensorflow.keras.layers import Dense
from tensorflow.keras.models import Sequential
from tensorflow.keras.optimizers import Adam, SGD

(X_train, y_train), (X_test, y_test) = tf.keras.datasets.mnist.load_data()

X_train = X_train.reshape(-1, 784) / 255.0
X_test = X_test.reshape(-1, 784) / 255.0


def create_model():
    return Sequential(
        [
            Dense(64, activation="relu", input_shape=(784,)),
            Dense(10, activation="softmax"),
        ]
    )


model_sgd = create_model()
model_sgd.compile(
    optimizer=SGD(learning_rate=0.01),
    loss="sparse_categorical_crossentropy",
    metrics=["accuracy"],
)
model_sgd.fit(X_train, y_train, epochs=5, verbose=0)
loss_sgd, acc_sgd = model_sgd.evaluate(X_test, y_test, verbose=0)

model_adam = create_model()
model_adam.compile(
    optimizer=Adam(learning_rate=0.001),
    loss="sparse_categorical_crossentropy",
    metrics=["accuracy"],
)
model_adam.fit(X_train, y_train, epochs=5, verbose=0)
loss_adam, acc_adam = model_adam.evaluate(X_test, y_test, verbose=0)

print("Performance Comparison")
print("----------------------")
print("SGD  Accuracy :", round(acc_sgd * 100, 2), "%")
print("Adam Accuracy :", round(acc_adam * 100, 2), "%")
