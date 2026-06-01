# DES Encryption in C#

## Overview

This project implements DES (Data Encryption Standard) encryption and decryption using C# and .NET.

The application supports key generation, file encryption, and file decryption through command-line arguments.

## Features

* Generate DES key
* Encrypt text files
* Decrypt encrypted files
* File-based encryption and decryption
* Simple command-line interface

## Project Structure

```text
DES-Encryption/
│
├── Program.cs
├── DESService.cs
├── KeySet.cs
├── DESConstants.cs
├── DES-Encryption.csproj
│
└── TestFiles/
    ├── input.txt
    ├── key.key
    ├── encrypted.bin
    └── output.txt
```

## Usage

### Generate Key

```bash
-g key.key
```

### Encrypt File

```bash
-e key.key input.txt encrypted.bin
```

### Decrypt File

```bash
-d key.key encrypted.bin output.txt
```

## Technologies Used

* C#
* .NET 8
* DES Cryptography

## Author

Md. Mushfiqur Rahman Rahul

## Output

The program successfully:

1. Generates a DES key.
2. Encrypts the input file.
3. Decrypts the encrypted file.
4. Produces output identical to the original input.
