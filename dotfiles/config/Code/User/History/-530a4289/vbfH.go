// Package handler user
package handler

import (
	"github.com/EliasArruda/Velyn/internal/auth/service"
	"github.com/labstack/echo/v5"
)

type (
	UserHandler interface {
		RegisterUser(c *echo.Context) error
		LoginUser(c *echo.Context) error
		DeleteUser(c *echo.Context) error
	}
	userHandler struct {
		svc service.UserService
	}
)

func NewUserHandler(svc service.UserService) UserHandler {
	return &userHandler{svc}
}
