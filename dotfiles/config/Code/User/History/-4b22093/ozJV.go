// Package router auth
package router

import (
	"github.com/EliasArruda/Velyn/internal/auth/handler"
	"github.com/labstack/echo/v5"
)

func UserRouter(c *echo.Echo, hand handler.UserHandler) {
	router := c.Group("api/users")
	router.POST("/register", hand.RegisterUser)
	router.POST("/login", hand., m ...echo.MiddlewareFunc()
}
