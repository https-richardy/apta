global using System.Diagnostics.CodeAnalysis;
global using System.Net.Mime;
global using System.Security.Claims;
global using System.Text.Json;
global using System.Text.Json.Serialization;

global using Microsoft.OpenApi;
global using Microsoft.IdentityModel.Tokens;

global using Microsoft.AspNetCore.OpenApi;
global using Microsoft.AspNetCore.Http.Features;
global using Microsoft.AspNetCore.Server.Kestrel.Core;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.ApiExplorer;
global using Microsoft.AspNetCore.Mvc.ModelBinding;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Authorization;

global using Apta.Domain.Errors;
global using Apta.Application.Transport;
global using Apta.Application.Transport.Administrators;
global using Apta.Application.Transport.Customers;
global using Apta.Application.Transport.Offers;
global using Apta.Application.Transport.Proposals;
global using Apta.Application.Transport.Quotas;
global using Apta.Application.Transport.Simulations;

global using Apta.WebApi.Authentication;
global using Apta.WebApi.Binders;
global using Apta.WebApi.Extensions;
global using Apta.WebApi.Transformers;
global using Apta.WebApi.Metadata;

global using Apta.Infrastructure.IoC.Configurations;
global using Apta.Infrastructure.IoC.Extensions;

global using Markdig;
global using Markdig.Syntax;

global using FluentValidation.AspNetCore;
global using Flurl;

global using Scalar.AspNetCore;
global using Dispattchr.Contracts;
global using HttpsRichardy.Internal.Essentials.Patterns;

global using Serilog;
global using Sentry.Serilog;
