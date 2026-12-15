﻿using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authnomaly.Migrations
{
    /// <inheritdoc />
    public partial class yarp_ids_to_uuid : Migration
    {
        private const string NoUuid = "'00000000-0000-0000-0000-000000000000'";
        private const string NoText = "''";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // rows added by hand before this migration; 'authnomaly-default' can't become a uuid, the defaults come back at the end
            foreach (string table in ReusableTables)
            {
                migrationBuilder.Sql($"""DELETE FROM "{table}" WHERE "Id" = 'authnomaly-default';""");
            }

            // text and uuid can't be compared, so no foreign key survives while one of its two columns is still text
            DropForeignKeys(migrationBuilder);
            // EF's AlterColumn writes no USING, and Postgres won't turn text into uuid without one
            ChangeIdColumns(migrationBuilder, "uuid");
            AddForeignKeys(migrationBuilder);

            // a function's parameter types are part of its identity: CREATE OR REPLACE with uuid would add a second function
            DropFunctions(migrationBuilder, "text");
            CreateFunctions(migrationBuilder, "uuid", NoUuid);

            InsertDefaults(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DeleteDefaults(migrationBuilder);

            DropFunctions(migrationBuilder, "uuid");
            CreateFunctions(migrationBuilder, "text", NoText);

            DropForeignKeys(migrationBuilder);
            ChangeIdColumns(migrationBuilder, "text");
            AddForeignKeys(migrationBuilder);
        }

        private static readonly string[] ReusableTables =
        [
            "ClusterCustomActiveHealthCheckConfigurations",
            "ClusterCustomPassiveHealthCheckConfigurations",
            "ClusterCustomHttpClientConfigurations",
            "ClusterCustomHttpRequestConfigurations",
            "ClusterCustomSessionAffinityConfigurations",
            "CustomCorsPolicies",
            "CustomTimeoutPolicies"
        ];

        // default rows: first 64 bits zero (a UUID v7 starts with its creation time, so it never does),
        // last 64 bits the start of the SHA-256 of the entity's class name; the same ids are in .env (DEFAULT_*_ID), read by Utils/EntityIds
        private static void InsertDefaults(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 INSERT INTO "ClusterCustomActiveHealthCheckConfigurations"
                                 ("Id","Enabled","Interval","Timeout","Policy","Path","Query")
                                 VALUES ('00000000-0000-0000-681e-99361a09ccf7',false,interval '15 seconds',interval '10 seconds','ConsecutiveFailures',NULL,NULL);

                                 INSERT INTO "ClusterCustomPassiveHealthCheckConfigurations"
                                 ("Id","Enabled","Policy","ReactivationPeriod")
                                 VALUES ('00000000-0000-0000-c88e-a1191d761de0',false,'TransportFailureRate',NULL);

                                 INSERT INTO "ClusterCustomHttpClientConfigurations"
                                 ("Id","SslProtocols","AcceptAnyServerCertificate","MaxConnectionsPerServer",
                                 "EnableMultipleHttp2Connections","RequestHeaderEncoding","ResponseHeaderEncoding",
                                 "ProxyAddress","ProxyBypassOnLocal","ProxyUseDefaultCredentials")
                                 VALUES ('00000000-0000-0000-e20c-0f96c37d53ea',0,false,2147483647,true,NULL,NULL,NULL,NULL,NULL);

                                 INSERT INTO "ClusterCustomHttpRequestConfigurations"
                                 ("Id","ActivityTimeout","Version","HttpVersionPolicy")
                                 VALUES ('00000000-0000-0000-262b-25d982917b39',interval '100 seconds','2.0',0);

                                 INSERT INTO "ClusterCustomSessionAffinityConfigurations"
                                 ("Id","Enabled","Policy","FailurePolicy","AffinityKeyName","CookiePath",
                                 "CookieDomain","CookieHttpOnly","CookieSecurePolicy","CookieSameSiteMode",
                                 "CookieExpiration","CookieMaxAge","CookieIsEssential")
                                 VALUES ('00000000-0000-0000-0b76-e070af3ea374',false,'HashCookie','Redistribute','.Authnomaly.Affinity',NULL,
                                 NULL,true,2,-1,NULL,NULL,false);

                                 INSERT INTO "CustomCorsPolicies"
                                 ("Id","Origins","Methods","Headers","ExposedHeaders","AllowCredentials",
                                 "AllowWildcardSubdomains","PreflightMaxAge")
                                 VALUES ('00000000-0000-0000-7b47-e76c55e4e2c0','{}','{}','{}','{}',false,false,NULL);

                                 INSERT INTO "CustomTimeoutPolicies" ("Id","Timeout","ResponseCode","TimeoutMessage")
                                 VALUES ('00000000-0000-0000-e1f6-50cf75d3f972',NULL,504,NULL);

                                 INSERT INTO "CustomTransformsConfigurations" ("Id")
                                 VALUES ('00000000-0000-0000-02e5-e0f2ae1e627b');
                                 """);
        }

        private static void DeleteDefaults(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 DELETE FROM "ClusterCustomActiveHealthCheckConfigurations" WHERE "Id" = '00000000-0000-0000-681e-99361a09ccf7';
                                 DELETE FROM "ClusterCustomPassiveHealthCheckConfigurations" WHERE "Id" = '00000000-0000-0000-c88e-a1191d761de0';
                                 DELETE FROM "ClusterCustomHttpClientConfigurations" WHERE "Id" = '00000000-0000-0000-e20c-0f96c37d53ea';
                                 DELETE FROM "ClusterCustomHttpRequestConfigurations" WHERE "Id" = '00000000-0000-0000-262b-25d982917b39';
                                 DELETE FROM "ClusterCustomSessionAffinityConfigurations" WHERE "Id" = '00000000-0000-0000-0b76-e070af3ea374';
                                 DELETE FROM "CustomCorsPolicies" WHERE "Id" = '00000000-0000-0000-7b47-e76c55e4e2c0';
                                 DELETE FROM "CustomTimeoutPolicies" WHERE "Id" = '00000000-0000-0000-e1f6-50cf75d3f972';
                                 DELETE FROM "CustomTransformsConfigurations" WHERE "Id" = '00000000-0000-0000-02e5-e0f2ae1e627b';
                                 """);
        }

        private static void ChangeIdColumns(MigrationBuilder migrationBuilder, string type)
        {
            migrationBuilder.Sql($"""
                                  ALTER TABLE "ClusterCustomActiveHealthCheckConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "ClusterCustomPassiveHealthCheckConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "ClusterCustomHttpClientConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "ClusterCustomHttpRequestConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "ClusterCustomSessionAffinityConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "CustomCorsPolicies" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "CustomTimeoutPolicies" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "CustomTransformsConfigurations" ALTER COLUMN "Id" TYPE {type} USING "Id"::{type};
                                  ALTER TABLE "CustomRouteTransforms"
                                      ALTER COLUMN "TransformsConfigId" TYPE {type} USING "TransformsConfigId"::{type};
                                  ALTER TABLE "CustomClustersConfigurations"
                                      ALTER COLUMN "Id" TYPE {type} USING "Id"::{type},
                                      ALTER COLUMN "ActiveHealthCheckId" TYPE {type} USING "ActiveHealthCheckId"::{type},
                                      ALTER COLUMN "PassiveHealthCheckId" TYPE {type} USING "PassiveHealthCheckId"::{type},
                                      ALTER COLUMN "CustomHttpClientConfigId" TYPE {type} USING "CustomHttpClientConfigId"::{type},
                                      ALTER COLUMN "CustomHttpRequestConfigId" TYPE {type} USING "CustomHttpRequestConfigId"::{type},
                                      ALTER COLUMN "CustomSessionAffinityId" TYPE {type} USING "CustomSessionAffinityId"::{type};
                                  ALTER TABLE "ClusterCustomDestinations"
                                      ALTER COLUMN "ClusterId" TYPE {type} USING "ClusterId"::{type};
                                  ALTER TABLE "CustomRoutesConfigurations"
                                      ALTER COLUMN "Id" TYPE {type} USING "Id"::{type},
                                      ALTER COLUMN "ClusterId" TYPE {type} USING "ClusterId"::{type},
                                      ALTER COLUMN "TransformsConfigId" TYPE {type} USING "TransformsConfigId"::{type},
                                      ALTER COLUMN "TimeoutPolicyId" TYPE {type} USING "TimeoutPolicyId"::{type},
                                      ALTER COLUMN "CorsPolicyId" TYPE {type} USING "CorsPolicyId"::{type};
                                  ALTER TABLE "RegisteredClientApplications"
                                      ALTER COLUMN "Id" TYPE {type} USING "Id"::{type},
                                      ALTER COLUMN "RouteConfigId" TYPE {type} USING "RouteConfigId"::{type};
                                  """);
        }

        // names as EF made them, cut to Postgres' 63 characters
        private static readonly (string Name, string Table, string Column, string PrincipalTable, ReferentialAction OnDelete)[] ForeignKeys =
        [
            ("FK_CustomClustersConfigurations_ClusterCustomActiveHealthCheck~", "CustomClustersConfigurations", "ActiveHealthCheckId", "ClusterCustomActiveHealthCheckConfigurations", ReferentialAction.Restrict),
            ("FK_CustomClustersConfigurations_ClusterCustomPassiveHealthChec~", "CustomClustersConfigurations", "PassiveHealthCheckId", "ClusterCustomPassiveHealthCheckConfigurations", ReferentialAction.Restrict),
            ("FK_CustomClustersConfigurations_ClusterCustomHttpClientConfigu~", "CustomClustersConfigurations", "CustomHttpClientConfigId", "ClusterCustomHttpClientConfigurations", ReferentialAction.Restrict),
            ("FK_CustomClustersConfigurations_ClusterCustomHttpRequestConfig~", "CustomClustersConfigurations", "CustomHttpRequestConfigId", "ClusterCustomHttpRequestConfigurations", ReferentialAction.Restrict),
            ("FK_CustomClustersConfigurations_ClusterCustomSessionAffinityCo~", "CustomClustersConfigurations", "CustomSessionAffinityId", "ClusterCustomSessionAffinityConfigurations", ReferentialAction.Restrict),
            ("FK_ClusterCustomDestinations_CustomClustersConfigurations_Clus~", "ClusterCustomDestinations", "ClusterId", "CustomClustersConfigurations", ReferentialAction.Cascade),
            ("FK_CustomRoutesConfigurations_CustomClustersConfigurations_Clu~", "CustomRoutesConfigurations", "ClusterId", "CustomClustersConfigurations", ReferentialAction.Cascade),
            ("FK_CustomRoutesConfigurations_CustomCorsPolicies_CorsPolicyId", "CustomRoutesConfigurations", "CorsPolicyId", "CustomCorsPolicies", ReferentialAction.Restrict),
            ("FK_CustomRoutesConfigurations_CustomTimeoutPolicies_TimeoutPol~", "CustomRoutesConfigurations", "TimeoutPolicyId", "CustomTimeoutPolicies", ReferentialAction.Restrict),
            ("FK_CustomRoutesConfigurations_CustomTransformsConfigurations_T~", "CustomRoutesConfigurations", "TransformsConfigId", "CustomTransformsConfigurations", ReferentialAction.Restrict),
            ("FK_CustomRouteTransforms_CustomTransformsConfigurations_Transf~", "CustomRouteTransforms", "TransformsConfigId", "CustomTransformsConfigurations", ReferentialAction.Cascade),
            ("FK_RegisteredClientApplications_CustomRoutesConfigurations_Rou~", "RegisteredClientApplications", "RouteConfigId", "CustomRoutesConfigurations", ReferentialAction.Cascade)
        ];

        private static void DropForeignKeys(MigrationBuilder migrationBuilder)
        {
            foreach (var fk in ForeignKeys)
            {
                migrationBuilder.DropForeignKey(name: fk.Name, table: fk.Table);
            }
        }

        private static void AddForeignKeys(MigrationBuilder migrationBuilder)
        {
            foreach (var fk in ForeignKeys)
            {
                migrationBuilder.AddForeignKey(
                    name: fk.Name,
                    table: fk.Table,
                    column: fk.Column,
                    principalTable: fk.PrincipalTable,
                    principalColumn: "Id",
                    onDelete: fk.OnDelete);
            }
        }

        private static void DropFunctions(MigrationBuilder migrationBuilder, string id)
        {
            migrationBuilder.Sql($"""
                                  DROP FUNCTION public.add_cluster_custom_active_health_check({id}, boolean, interval, interval, text, text, text);
                                  DROP FUNCTION public.add_cluster_custom_passive_health_check({id}, boolean, text, interval);
                                  DROP FUNCTION public.add_cluster_custom_http_client_config({id}, integer, boolean, integer, boolean, text, text, text, boolean, boolean);
                                  DROP FUNCTION public.add_cluster_custom_http_request_config({id}, interval, text, integer);
                                  DROP FUNCTION public.add_cluster_custom_session_affinity({id}, boolean, text, text, text, text, text, boolean, integer, integer, interval, interval, boolean);
                                  DROP FUNCTION public.add_custom_cors_policy({id}, text[], text[], text[], text[], boolean, boolean, interval);
                                  DROP FUNCTION public.add_custom_timeout_policy({id}, interval, integer, text);
                                  DROP FUNCTION public.add_custom_cluster_configuration({id}, text, {id}, {id}, {id}, {id}, {id}, text, hstore);
                                  DROP FUNCTION public.add_custom_route_config({id}, bigint, integer, jsonb, {id}, hstore, {id}, {id}, {id}, interval);
                                  DROP FUNCTION public.add_registered_client_application({id}, {id}, bigint);
                                  """);
        }

        // id is the type of every id parameter and of the result; noId is what the result starts as
        private static void CreateFunctions(MigrationBuilder migrationBuilder, string id, string noId)
        {
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_active_health_check(p_id {id}, p_enabled boolean, p_interval interval, p_timeout interval, p_policy text, p_path text, p_query text)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "ClusterCustomActiveHealthCheckConfigurations"
                                      ("Id","Enabled","Interval","Timeout","Policy","Path","Query")
                                      VALUES (p_id,p_enabled,p_interval,p_timeout,p_policy,p_path,p_query)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_passive_health_check(p_id {id}, p_enabled boolean, p_policy text, p_reactivation_period interval)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "ClusterCustomPassiveHealthCheckConfigurations"
                                      ("Id","Enabled","Policy","ReactivationPeriod")
                                      VALUES (p_id,p_enabled,p_policy,p_reactivation_period)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_http_client_config(p_id {id}, p_ssl_protocols integer, p_accept_any_server_certificate boolean, p_max_connections_per_server integer, p_enable_multiple_http2_connections boolean, p_request_header_encoding text, p_response_header_encoding text, p_proxy_adress text, p_bypass_on_local boolean, p_proxy_use_default_credentials boolean)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "ClusterCustomHttpClientConfigurations"
                                      ("Id","SslProtocols","AcceptAnyServerCertificate","MaxConnectionsPerServer",
                                      "EnableMultipleHttp2Connections","RequestHeaderEncoding","ResponseHeaderEncoding",
                                      "ProxyAddress","ProxyBypassOnLocal","ProxyUseDefaultCredentials")
                                      VALUES (p_id,p_ssl_protocols,p_accept_any_server_certificate,p_max_connections_per_server,
                                      p_enable_multiple_http2_connections,p_request_header_encoding,p_response_header_encoding,
                                      p_proxy_adress,p_bypass_on_local,p_proxy_use_default_credentials)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_http_request_config(p_id {id}, p_activity_timeout interval, p_version text, p_http_version_policy integer)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "ClusterCustomHttpRequestConfigurations"
                                      ("Id","ActivityTimeout","Version","HttpVersionPolicy")
                                      VALUES (p_id,p_activity_timeout,p_version,p_http_version_policy)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_session_affinity(p_id {id}, p_enabled boolean, p_policy text, p_failure_policy text, p_affinity_key_name text, p_cookie_path text, p_cookie_domain text, p_cookie_http_only boolean, p_cookie_secure_policy integer, p_cookie_same_site_mode integer, p_cookie_expiration interval, p_cookie_max_age interval, p_cookie_is_essential boolean)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "ClusterCustomSessionAffinityConfigurations"
                                      ("Id","Enabled","Policy","FailurePolicy","AffinityKeyName","CookiePath",
                                      "CookieDomain","CookieHttpOnly","CookieSecurePolicy","CookieSameSiteMode",
                                      "CookieExpiration","CookieMaxAge","CookieIsEssential")
                                      VALUES (p_id,p_enabled,p_policy,p_failure_policy,p_affinity_key_name,p_cookie_path,
                                      p_cookie_domain,p_cookie_http_only,p_cookie_secure_policy,p_cookie_same_site_mode,
                                      p_cookie_expiration,p_cookie_max_age,p_cookie_is_essential)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_custom_cors_policy(p_id {id}, p_origins text[], p_methods text[], p_headers text[], p_exposed_headers text[], p_allow_credentials boolean, p_allow_wildcard_subdomains boolean, p_preflight_max_age interval)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "CustomCorsPolicies"
                                      ("Id","Origins","Methods","Headers","ExposedHeaders","AllowCredentials",
                                      "AllowWildcardSubdomains","PreflightMaxAge")
                                      VALUES (p_id,p_origins,p_methods,p_headers,p_exposed_headers,p_allow_credentials,
                                      p_allow_wildcard_subdomains,p_preflight_max_age)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_custom_timeout_policy(p_id {id}, p_timeout interval, p_response_code integer, p_timeout_message text)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "CustomTimeoutPolicies" ("Id","Timeout","ResponseCode","TimeoutMessage")
                                      VALUES (p_id,p_timeout,p_response_code,p_timeout_message)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_custom_cluster_configuration(p_id {id}, p_load_balancing_policy text, p_passive_health_check_id {id}, p_active_health_check_id {id}, p_custom_http_client_config_id {id}, p_custom_http_request_config_id {id}, p_custom_session_affinity_id {id}, p_available_destinations_policy text, p_metadata hstore)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "CustomClustersConfigurations"
                                      ("Id","LoadBalancingPolicy","PassiveHealthCheckId","ActiveHealthCheckId",
                                      "CustomHttpClientConfigId","CustomHttpRequestConfigId","CustomSessionAffinityId",
                                      "AvailableDestinationsPolicy","Metadata")
                                      VALUES (p_id,p_load_balancing_policy,p_passive_health_check_id
                                      ,p_active_health_check_id,p_custom_http_client_config_id
                                      ,p_custom_http_request_config_id,p_custom_session_affinity_id
                                      ,p_available_destinations_policy,p_metadata)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_custom_route_config(p_id {id}, p_max_request_body_size bigint, p_order integer, p_match jsonb, p_cluster_id {id}, p_metadata hstore, p_transforms_config_id {id}, p_timeout_policy_id {id}, p_cors_policy_id {id}, p_timeout interval)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "CustomRoutesConfigurations"
                                      ("Id","MaxRequestBodySize","Order","Match","ClusterId","Metadata",
                                      "TransformsConfigId","TimeoutPolicyId","CorsPolicyId","Timeout")
                                      VALUES (p_id,p_max_request_body_size,p_order,p_match,p_cluster_id,p_metadata,
                                      p_transforms_config_id,p_timeout_policy_id,p_cors_policy_id,p_timeout)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
            migrationBuilder.Sql($"""
                                  CREATE OR REPLACE FUNCTION public.add_registered_client_application(p_id {id}, p_route_config_id {id}, p_owner_id bigint)
                                   RETURNS {id}
                                   LANGUAGE plpgsql
                                  AS $function$
                                  declare
                                      Value {id} := {noId};
                                  begin
                                      INSERT INTO "RegisteredClientApplications"
                                      ("Id","RouteConfigId","OwnerId")
                                      VALUES (p_id,p_route_config_id,p_owner_id)
                                      RETURNING "Id" INTO Value;
                                      return Value;
                                  end;
                                  $function$;
                                  """);
        }
    }
}
