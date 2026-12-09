using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Authnomaly.Migrations
{
    /// <inheritdoc />
    public partial class YarpConfigMappedToSQL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:hstore", ",,");

            migrationBuilder.CreateTable(
                name: "ClusterCustomActiveHealthCheckConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: true),
                    Interval = table.Column<TimeSpan>(type: "interval", nullable: true),
                    Timeout = table.Column<TimeSpan>(type: "interval", nullable: true),
                    Policy = table.Column<string>(type: "text", nullable: true),
                    Path = table.Column<string>(type: "text", nullable: true),
                    Query = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCustomActiveHealthCheckConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClusterCustomHttpClientConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SslProtocols = table.Column<int>(type: "integer", nullable: true),
                    AcceptAnyServerCertificate = table.Column<bool>(type: "boolean", nullable: true),
                    MaxConnectionsPerServer = table.Column<int>(type: "integer", nullable: true),
                    EnableMultipleHttp2Connections = table.Column<bool>(type: "boolean", nullable: true),
                    RequestHeaderEncoding = table.Column<string>(type: "text", nullable: true),
                    ResponseHeaderEncoding = table.Column<string>(type: "text", nullable: true),
                    ProxyAddress = table.Column<string>(type: "text", nullable: true),
                    ProxyBypassOnLocal = table.Column<bool>(type: "boolean", nullable: true),
                    ProxyUseDefaultCredentials = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCustomHttpClientConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClusterCustomHttpRequestConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ActivityTimeout = table.Column<TimeSpan>(type: "interval", nullable: true),
                    Version = table.Column<string>(type: "text", nullable: true),
                    HttpVersionPolicy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCustomHttpRequestConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClusterCustomPassiveHealthCheckConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: true),
                    Policy = table.Column<string>(type: "text", nullable: true),
                    ReactivationPeriod = table.Column<TimeSpan>(type: "interval", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCustomPassiveHealthCheckConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClusterCustomSessionAffinityConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: true),
                    Policy = table.Column<string>(type: "text", nullable: true),
                    FailurePolicy = table.Column<string>(type: "text", nullable: true),
                    AffinityKeyName = table.Column<string>(type: "text", nullable: false),
                    CookiePath = table.Column<string>(type: "text", nullable: true),
                    CookieDomain = table.Column<string>(type: "text", nullable: true),
                    CookieHttpOnly = table.Column<bool>(type: "boolean", nullable: true),
                    CookieSecurePolicy = table.Column<int>(type: "integer", nullable: true),
                    CookieSameSiteMode = table.Column<int>(type: "integer", nullable: true),
                    CookieExpiration = table.Column<TimeSpan>(type: "interval", nullable: true),
                    CookieMaxAge = table.Column<TimeSpan>(type: "interval", nullable: true),
                    CookieIsEssential = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCustomSessionAffinityConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomCorsPolicies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Origins = table.Column<ISet<string>>(type: "text[]", nullable: false),
                    Methods = table.Column<ISet<string>>(type: "text[]", nullable: false),
                    Headers = table.Column<ISet<string>>(type: "text[]", nullable: false),
                    ExposedHeaders = table.Column<ISet<string>>(type: "text[]", nullable: false),
                    AllowCredentials = table.Column<bool>(type: "boolean", nullable: false),
                    AllowWildcardSubdomains = table.Column<bool>(type: "boolean", nullable: false),
                    PreflightMaxAge = table.Column<TimeSpan>(type: "interval", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomCorsPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomTimeoutPolicies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Timeout = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ResponseCode = table.Column<int>(type: "integer", nullable: true),
                    TimeoutMessage = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomTimeoutPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomTransformsConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomTransformsConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomClustersConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    LoadBalancingPolicy = table.Column<string>(type: "text", nullable: true),
                    PassiveHealthCheckId = table.Column<string>(type: "text", nullable: true),
                    ActiveHealthCheckId = table.Column<string>(type: "text", nullable: true),
                    CustomHttpClientConfigId = table.Column<string>(type: "text", nullable: true),
                    CustomHttpRequestConfigId = table.Column<string>(type: "text", nullable: true),
                    CustomSessionAffinityId = table.Column<string>(type: "text", nullable: true),
                    AvailableDestinationsPolicy = table.Column<string>(type: "text", nullable: true),
                    Metadata = table.Column<Dictionary<string, string>>(type: "hstore", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomClustersConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomClustersConfigurations_ClusterCustomActiveHealthCheck~",
                        column: x => x.ActiveHealthCheckId,
                        principalTable: "ClusterCustomActiveHealthCheckConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomClustersConfigurations_ClusterCustomHttpClientConfigu~",
                        column: x => x.CustomHttpClientConfigId,
                        principalTable: "ClusterCustomHttpClientConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomClustersConfigurations_ClusterCustomHttpRequestConfig~",
                        column: x => x.CustomHttpRequestConfigId,
                        principalTable: "ClusterCustomHttpRequestConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomClustersConfigurations_ClusterCustomPassiveHealthChec~",
                        column: x => x.PassiveHealthCheckId,
                        principalTable: "ClusterCustomPassiveHealthCheckConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomClustersConfigurations_ClusterCustomSessionAffinityCo~",
                        column: x => x.CustomSessionAffinityId,
                        principalTable: "ClusterCustomSessionAffinityConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomRouteTransforms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    Parameters = table.Column<Dictionary<string, string>>(type: "hstore", nullable: false),
                    TransformsConfigId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRouteTransforms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRouteTransforms_CustomTransformsConfigurations_Transf~",
                        column: x => x.TransformsConfigId,
                        principalTable: "CustomTransformsConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomRoutesConfigurations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    MaxRequestBodySize = table.Column<long>(type: "bigint", nullable: true),
                    Order = table.Column<int>(type: "integer", nullable: true),
                    Match = table.Column<string>(type: "jsonb", nullable: false),
                    ClusterId = table.Column<string>(type: "text", nullable: false),
                    Metadata = table.Column<Dictionary<string, string>>(type: "hstore", nullable: true),
                    TransformsConfigId = table.Column<string>(type: "text", nullable: true),
                    TimeoutPolicyId = table.Column<string>(type: "text", nullable: true),
                    CorsPolicyId = table.Column<string>(type: "text", nullable: true),
                    Timeout = table.Column<TimeSpan>(type: "interval", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRoutesConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRoutesConfigurations_CustomClustersConfigurations_Clu~",
                        column: x => x.ClusterId,
                        principalTable: "CustomClustersConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomRoutesConfigurations_CustomCorsPolicies_CorsPolicyId",
                        column: x => x.CorsPolicyId,
                        principalTable: "CustomCorsPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomRoutesConfigurations_CustomTimeoutPolicies_TimeoutPol~",
                        column: x => x.TimeoutPolicyId,
                        principalTable: "CustomTimeoutPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomRoutesConfigurations_CustomTransformsConfigurations_T~",
                        column: x => x.TransformsConfigId,
                        principalTable: "CustomTransformsConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegisteredClientApplications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RouteConfigId = table.Column<string>(type: "text", nullable: false),
                    OwnerId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegisteredClientApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegisteredClientApplications_CustomRoutesConfigurations_Rou~",
                        column: x => x.RouteConfigId,
                        principalTable: "CustomRoutesConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RegisteredClientApplications_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomClustersConfigurations_ActiveHealthCheckId",
                table: "CustomClustersConfigurations",
                column: "ActiveHealthCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomClustersConfigurations_CustomHttpClientConfigId",
                table: "CustomClustersConfigurations",
                column: "CustomHttpClientConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomClustersConfigurations_CustomHttpRequestConfigId",
                table: "CustomClustersConfigurations",
                column: "CustomHttpRequestConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomClustersConfigurations_CustomSessionAffinityId",
                table: "CustomClustersConfigurations",
                column: "CustomSessionAffinityId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomClustersConfigurations_PassiveHealthCheckId",
                table: "CustomClustersConfigurations",
                column: "PassiveHealthCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutesConfigurations_ClusterId",
                table: "CustomRoutesConfigurations",
                column: "ClusterId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutesConfigurations_CorsPolicyId",
                table: "CustomRoutesConfigurations",
                column: "CorsPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutesConfigurations_TimeoutPolicyId",
                table: "CustomRoutesConfigurations",
                column: "TimeoutPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutesConfigurations_TransformsConfigId",
                table: "CustomRoutesConfigurations",
                column: "TransformsConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteTransforms_TransformsConfigId_Order",
                table: "CustomRouteTransforms",
                columns: new[] { "TransformsConfigId", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredClientApplications_OwnerId",
                table: "RegisteredClientApplications",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredClientApplications_RouteConfigId",
                table: "RegisteredClientApplications",
                column: "RouteConfigId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomRouteTransforms");

            migrationBuilder.DropTable(
                name: "RegisteredClientApplications");

            migrationBuilder.DropTable(
                name: "CustomRoutesConfigurations");

            migrationBuilder.DropTable(
                name: "CustomClustersConfigurations");

            migrationBuilder.DropTable(
                name: "CustomCorsPolicies");

            migrationBuilder.DropTable(
                name: "CustomTimeoutPolicies");

            migrationBuilder.DropTable(
                name: "CustomTransformsConfigurations");

            migrationBuilder.DropTable(
                name: "ClusterCustomActiveHealthCheckConfigurations");

            migrationBuilder.DropTable(
                name: "ClusterCustomHttpClientConfigurations");

            migrationBuilder.DropTable(
                name: "ClusterCustomHttpRequestConfigurations");

            migrationBuilder.DropTable(
                name: "ClusterCustomPassiveHealthCheckConfigurations");

            migrationBuilder.DropTable(
                name: "ClusterCustomSessionAffinityConfigurations");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:hstore", ",,");
        }
    }
}
