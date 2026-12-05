// Package dto
package dto

import jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"

type (
	UserClaims struct {
		*jwttoken.BaseClaims
		Email string `json:"email"`
		Name  string `json:"name"`
	}
	UserRequestDTO struct {
		Username string `json:"username"`
		Email    string `json:"email"`
		Password string `json:"password"`
		Name     string `json:"name"`
	}

	UserLoginDTO struct {
		Email    string `json:"email"`
		Password string `json:"password"`
	}
)
