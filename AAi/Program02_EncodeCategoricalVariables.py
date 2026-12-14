import pandas as pd
from sklearn.preprocessing import LabelEncoder, OneHotEncoder

data = {
    "Name": ["Alice", "Bob", "Charlie", "David"],
    "Gender": ["Female", "Male", "Male", "Female"],
    "Department": ["HR", "IT", "Finance", "IT"],
}

df = pd.DataFrame(data)

print("Original Dataset:")
print(df)

label_encoder = LabelEncoder()
df["Gender_Label"] = label_encoder.fit_transform(df["Gender"])

print("\nDataset after Label Encoding:")
print(df)

onehot_encoder = OneHotEncoder(sparse_output=False)
department_encoded = onehot_encoder.fit_transform(df[["Department"]])
encoded_df = pd.DataFrame(
    department_encoded,
    columns=onehot_encoder.get_feature_names_out(["Department"]),
)
final_df = pd.concat([df, encoded_df], axis=1)

print("\nDataset after One-Hot Encoding:")
print(final_df)
