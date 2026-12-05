// Package handler
package handler

import (
	"net/http"

	"github.com/EliasArruda/Velyn/internal/auth/dto"
	"github.com/EliasArruda/Velyn/internal/auth/errors"
	authcontext "github.com/EliasArruda/Velyn/internal/auth/handler/authContext"
	"github.com/labstack/echo/v5"
)

func (hand *userHandler) RegisterUser(c *echo.Context) error {
	var params dto.UserRequestDTO
	if err := c.Bind(&params); err != nil {
		return echo.NewHTTPError(http.StatusBadRequest, errors.ErrInvalidInput.Error())
	}

	token, err := hand.svc.CreateUser(c.Request().Context(), &params)
	if err != nil {
		return err
	}

	return c.String(http.StatusOK, token)
}

func (hand *userHandler) LoginUser(c *echo.Context) error {
	var params *dto.UserLoginDTO
	if err := c.Bind(&params); err != nil {
		return echo.NewHTTPError(http.StatusBadRequest, errors.ErrInvalidInput.Error())
	}

	token, err := hand.svc.LoginUser(c.Request().Context(), params)
	if err != nil {
		return echo.NewHTTPError(http.StatusBadRequest, err.Error())
	}

	return c.String(http.StatusOK, token)
}

func (hand *userHandler) DeleteUser(c *echo.Context) error {
	id, err := authcontext.ExtractSubject(c)
	if err != nil {
		return err
	}

	if err := hand.svc.DeleteUser(c.Request().Context(), id); err != nil {
		return echo.NewHTTPError(http.StatusBadRequest, err.Error())
	}

	return c.String(http.StatusOK, "User successfully deleted")
}
