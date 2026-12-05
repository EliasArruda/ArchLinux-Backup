// Package errors
package errors

import "errors"

var (
	// User errors
	ErrUserNotFound       = errors.New("user not found")
	ErrUserAlreadyExists  = errors.New("user already exists")
	ErrEmailAlreadyExists = errors.New("email already exists")
	ErrUsernameTaken      = errors.New("username already taken")

	// Authentication errors
	ErrInvalidCredentials = errors.New("invalid credentials")
	ErrInvalidToken       = errors.New("invalid token")
	ErrExpiredToken       = errors.New("expired token")
	ErrUnauthorized       = errors.New("unauthorized")

	// Authorization errors
	ErrForbidden = errors.New("forbidden")

	// Validation errors
	ErrInvalidInput = errors.New("invalid input")
	ErrMissingField = errors.New("missing required field")

	// Database errors
	ErrDatabase       = errors.New("database error")
	ErrRecordNotFound = errors.New("record not found")

	// Generic errors
	ErrInternalServer = errors.New("internal server error")
)
