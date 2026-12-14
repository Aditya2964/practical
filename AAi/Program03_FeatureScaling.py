import pandas as pd
from sklearn.preprocessing import MinMaxScaler, StandardScaler

data = {
    "Age": [18, 22, 25, 30, 35],
    "Salary": [25000, 35000, 45000, 55000, 65000],
}

df = pd.DataFrame(data)

print("Original Dataset:")
print(df)

min_max_scaler = MinMaxScaler()
normalized_data = min_max_scaler.fit_transform(df)
normalized_df = pd.DataFrame(normalized_data, columns=df.columns)

print("\nDataset after Normalization:")
print(normalized_df)

standard_scaler = StandardScaler()
standardized_data = standard_scaler.fit_transform(df)
standardized_df = pd.DataFrame(standardized_data, columns=df.columns)

print("\nDataset after Standardization:")
print(standardized_df)
