global using System.Security.Claims;

global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.AspNetCore.Components;
global using Microsoft.AspNetCore.Components.Authorization;
global using Microsoft.FluentUI.AspNetCore.Components;

global using Apta.WebUI.Transport;
global using Apta.WebUI.Transport.Administrators;
global using Apta.WebUI.Transport.Authentication;
global using Apta.WebUI.Transport.Customers;
global using Apta.WebUI.Transport.Offers;
global using Apta.WebUI.Transport.Proposals;
global using Apta.WebUI.Transport.Simulations;
global using Apta.WebUI.Pages.Shared;
global using Apta.WebUI.Pages.Authentication.Components;
global using Apta.WebUI.Pages.Administrators.Components.Content;
global using Apta.WebUI.Pages.Administrators.Components.Forms;
global using Apta.WebUI.Pages.Administrators.Components.Tables;
global using Apta.WebUI.Pages.Customers.Components.Content;
global using Apta.WebUI.Pages.Customers.Components.Tables;
global using Apta.WebUI.Pages.Customers.Components.Forms;
global using Apta.WebUI.Pages.Offers.Components.Content;
global using Apta.WebUI.Pages.Offers.Components.Tables;
global using Apta.WebUI.Pages.Offers.Components.Forms;
global using Apta.WebUI.Pages.Proposals.Components.Content;
global using Apta.WebUI.Pages.Proposals.Components.Tables;
global using Apta.WebUI.Pages.Proposals.Components.Kanban;
global using Apta.WebUI.Pages.Proposals.Components.Selects;
global using Apta.WebUI.Pages.Simulations.Components.Content;
global using Apta.WebUI.Pages.Simulations.Components.Cards;
global using Apta.WebUI.Pages.Simulations.Components.Forms;
global using Apta.WebUI.Pages.Simulations.Components.Sheets;
global using Apta.WebUI.Pages.Simulations.Components.Selects;
global using Apta.WebUI.Utilities;
global using Apta.WebUI.Clients.Interfaces;
global using Apta.WebUI.Services;
global using Apta.WebUI.Mapping;
global using Apta.WebUI.Authentication;
global using Apta.WebUI.Concepts;
global using Apta.WebUI.Extensions;
global using Apta.WebUI.Validators;

global using FluentValidation;
global using Bunit;
global using Bunit.TestDoubles;
global using AutoFixture;
global using Moq;
global using HttpsRichardy.Internal.Essentials.Patterns;
global using HttpsRichardy.Mapping;

global using Blazored.LocalStorage;
global using DotNetQuery.Core;
global using DotNetQuery.Extensions.DependencyInjection;

global using WireMock.Server;
global using WireMock.RequestBuilders;
global using WireMock.ResponseBuilders;
