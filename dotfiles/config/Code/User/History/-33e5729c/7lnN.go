// Package auth module
package auth

import (
	"github.com/EliasArruda/Velyn/internal/auth/handler"
	"github.com/EliasArruda/Velyn/internal/auth/repository"
	"github.com/EliasArruda/Velyn/internal/auth/router"
	"github.com/EliasArruda/Velyn/internal/auth/service"
	"github.com/EliasArruda/Velyn/pkg/config"
	velyn "github.com/EliasArruda/Velyn/pkg/database/out"
	"github.com/EliasArruda/Velyn/pkg/middleware"
	bcrypthash "github.com/EliasArruda/Velyn/pkg/security/bcryptHash"
	jwttoken "github.com/EliasArruda/Velyn/pkg/security/jwtToken"
	"github.com/jackc/pgx/v5/pgxpool"
	"github.com/labstack/echo/v5"
	"golang.org/x/crypto/bcrypt"
)

func NewAuthModule(pool *pgxpool.Pool, cfg *config.AppConfig, e *echo.Echo) {
	query := velyn.New(pool)
	tk := jwttoken.NewJwtToken(cfg.Key, cfg.Iss, cfg.Aud)
	bcr := bcrypthash.NewBcryptHash(bcrypt.DefaultCost)
	repo := repository.NewUserRepository(query)
	svc := service.NewUserService(repo, tk, bcr)
	hand := handler.NewUserHandler(svc)
	mid := middleware.NewMiddleware(cfg)
	router.UserRouter(e, hand, mid)
}
