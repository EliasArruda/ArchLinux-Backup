package main

import "fmt"

type HelloService struct{}

func (h *HelloService) Hello(name string) string {
	return fmt.Sprintf("Hello %v", name)
}
