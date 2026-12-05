using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace Testes;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<Program> where TProgram : class
{

}