from sklearn.datasets import load_iris
from sklearn.metrics import accuracy_score
from sklearn.model_selection import cross_val_score, train_test_split
from sklearn.tree import DecisionTreeClassifier

iris = load_iris()
X = iris.data
y = iris.target

model = DecisionTreeClassifier(random_state=42)

X_train, X_test, y_train, y_test = train_test_split(
    X, y, test_size=0.3, random_state=42
)

model.fit(X_train, y_train)
y_pred = model.predict(X_test)
train_test_accuracy = accuracy_score(y_test, y_pred)

print("Train-Test Split Accuracy: {:.2f}%".format(train_test_accuracy * 100))

cv_scores = cross_val_score(model, X, y, cv=5)

print("\nK-Fold Cross Validation Accuracy for each fold:")
print(cv_scores)
print("\nAverage K-Fold Accuracy: {:.2f}%".format(cv_scores.mean() * 100))
