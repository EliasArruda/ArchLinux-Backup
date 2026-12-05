// Package globalerrors
package globalerrors

import "errors"

var (
	ErrInternal           = errors.New("internal error")
	ErrUnexpected         = errors.New("unexpected error")
	ErrOperationFailed    = errors.New("operation failed")
	ErrProcessingFailed   = errors.New("processing failed")
	ErrServiceUnavailable = errors.New("service unavailable")
	ErrInvalidCredentials = errors.New("invalid credentials")
)
