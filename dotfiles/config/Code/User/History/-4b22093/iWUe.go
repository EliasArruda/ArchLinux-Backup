// Package router auth
package router

import (
	"github.com/EliasArruda/Velyn/internal/auth/handler"
	"github.com/EliasArruda/Velyn/pkg/middleware"
	"github.com/labstack/echo/v5"
)

func UserRouter(c *echo.Echo, hand handler.UserHandler, mid middleware.Middleware) {
	router := c.Group("api/users")
	router.POST("/register", hand.RegisterUser)
	router.POST("/login", hand.LoginUser)
	router.DELETE("/delete", hand.DeleteUser, mid.JWTMiddleware())
}
