using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authnomaly.Migrations
{
    /// <inheritdoc />
    public partial class YarpInsertFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_custom_timeout_policy(p_id text, p_timeout interval, p_response_code integer, p_timeout_message text)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
                                 begin
                                     INSERT INTO "CustomTimeoutPolicies" ("Id","Timeout","ResponseCode","TimeoutMessage")
                                     VALUES (p_id,p_timeout,p_response_code,p_timeout_message)
                                     RETURNING "Id" INTO Value;
                                     return Value;
                                 end;
                                 $function$;
                                 """);
            migrationBuilder.Sql("""
                                CREATE OR REPLACE FUNCTION public.add_cluster_custom_active_health_check(p_id text, p_enabled boolean, p_interval interval, p_timeout interval, p_policy text, p_path text, p_query text)
                             RETURNS text
                             LANGUAGE plpgsql
                            AS $function$
                            declare
                                Value text := '';
                            begin
                                INSERT INTO "ClusterCustomActiveHealthCheckConfigurations" 
                            	("Id","Enabled","Interval","Timeout","Policy","Path","Query")
                            	VALUES (p_id,p_enabled,p_interval,p_timeout,p_policy,p_path,p_query)
                                RETURNING "Id" INTO Value;
                                return Value;
                            end;
                            $function$
                            ;
                            """);
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_cluster_custom_http_client_confi(p_id text, p_ssl_protocols integer, p_accept_any_server_certificate boolean, p_max_connections_per_server integer, p_enable_multiple_http2_connections boolean, p_request_header_encoding text, p_response_header_encoding text, p_proxy_adress text, p_bypass_on_local boolean, p_proxy_use_default_credentials boolean)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
                                 begin
                                     INSERT INTO "ClusterCustomHttpClientConfigurations"
                                 	("Id","SslProtocls","AcceptAnyServerCertificate","MaxConnectionsPerServer",
                                 	"EnableMultipleHttp2Connections","RequestHeaderEncoding","ResponseHeaderEncoding",
                                 	"ProxyAdress","ProxyBypassOnLocal","ProxyUseDefaultCredentials")
                                 	VALUES (p_id,p_ssl_protocols,p_accept_any_server_certificate,p_max_connections_per_server,
                                 	p_enable_multiple_http2_connections,p_request_header_encoding,p_response_header_encoding,
                                 	p_proxy_adress,p_bypass_on_local,p_proxy_use_default_credentials)
                                     RETURNING "Id" INTO Value;
                                     return Value;
                                 end;
                                 $function$
                                 ;
                                 """);
            migrationBuilder.Sql("""
                                  CREATE OR REPLACE FUNCTION public.add_cluster_custom_http_client_config(p_id text, p_ssl_protocols integer, p_accept_any_server_certificate boolean, p_max_connections_per_server integer, p_enable_multiple_http2_connections boolean, p_request_header_encoding text, p_response_header_encoding text, p_proxy_adress text, p_bypass_on_local boolean, p_proxy_use_default_credentials boolean)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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
                                 $function$
                                 ;
                                 """);
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_cluster_custom_passive_health_check(p_id text, p_enabled boolean, p_policy text, p_reactivation_period interval)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
                                 begin
                                     INSERT INTO "ClusterCustomPassiveHealthCheckConfigurations" 
                                 	("Id","Enabled","Policy","ReactivationPeriod")
                                 	VALUES (p_id,p_enabled,p_policy,p_reactivation_period)
                                     RETURNING "Id" INTO Value;
                                     return Value;
                                 end;
                                 $function$;
                                 """);
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_cluster_custom_http_request_config(p_id text, p_activity_timeout interval, p_version text, p_http_version_policy integer)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
                                 begin
                                     INSERT INTO "ClusterCustomHttpRequestConfigurations"
                                 	("Id","ActivityTimeout","Version","HttpVersionPolicy")
                                 	VALUES (p_id,p_activity_timeout,p_version,p_http_version_policy)
                                     RETURNING "Id" INTO Value;
                                     return Value;
                                 end;
                                 $function$;
                                 """);
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_cluster_custom_session_affinity(p_id text, p_enabled boolean, p_policy text, p_failure_policy text, p_affinity_key_name text, p_cookie_path text, p_cookie_domain text, p_cookie_http_only boolean, p_cookie_secure_policy integer, p_cookie_same_site_mode integer, p_cookie_expiration interval, p_cookie_max_age interval, p_cookie_is_essential boolean)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_custom_cors_policy(p_id text, p_origins text[], p_methods text[], p_headers text[], p_exposed_headers text[], p_allow_credentials boolean, p_allow_wildcard_subdomains boolean, p_preflight_max_age interval)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_custom_cluster_configuration(p_id text, p_load_balancing_policy text, p_passive_health_check_id text, p_active_health_check_id text, p_custom_http_client_config_id text, p_custom_http_request_config_id text, p_custom_session_affinity_id text, p_available_destinations_policy text, p_metadata hstore)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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
            // p_max_request_body_size was integer, the entity sends a long (bigint): the old version has to go first,
            // CREATE OR REPLACE with a different parameter type would only add a second overload next to it
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_custom_route_config(text, integer, integer, jsonb, text, hstore, text, text, text, interval);");
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_custom_route_config(p_id text, p_max_request_body_size bigint, p_order integer, p_match jsonb, p_cluster_id text, p_metadata hstore, p_transforms_config_id text, p_timeout_policy_id text, p_cors_policy_id text, p_timeout interval)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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
            // same for p_owner_id: User.Id is a long, an integer parameter made every call "function does not exist"
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_registered_client_application(text, text, integer);");
            migrationBuilder.Sql("""
                                 CREATE OR REPLACE FUNCTION public.add_registered_client_application(p_id text, p_route_config_id text, p_owner_id bigint)
                                  RETURNS text
                                  LANGUAGE plpgsql
                                 AS $function$
                                 declare
                                     Value text := '';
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_custom_timeout_policy(text,text,interval,integer,text);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_active_health_check(p_id text, p_enabled boolean, p_interval interval, p_timeout interval, p_policy text, p_path text, p_query text);"); 
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_http_client_confi(p_id text, p_ssl_protocols integer, p_accept_any_server_certificate boolean, p_max_connections_per_server integer, p_enable_multiple_http2_connections boolean, p_request_header_encoding text, p_response_header_encoding text, p_proxy_adress text, p_bypass_on_local boolean, p_proxy_use_default_credentials boolean);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_http_client_config(p_id text, p_ssl_protocols integer, p_accept_any_server_certificate boolean, p_max_connections_per_server integer, p_enable_multiple_http2_connections boolean, p_request_header_encoding text, p_response_header_encoding text, p_proxy_adress text, p_bypass_on_local boolean, p_proxy_use_default_credentials boolean);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_passive_health_check(p_id text, p_enabled boolean, p_policy text, p_reactivation_period interval);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_http_request_config(p_id text, p_activity_timeout interval, p_version text, p_http_version_policy integer);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_cluster_custom_session_affinity(p_id text, p_enabled boolean, p_policy text, p_failure_policy text, p_affinity_key_name text, p_cookie_path text, p_cookie_domain text, p_cookie_http_only boolean, p_cookie_secure_policy integer, p_cookie_same_site_mode integer, p_cookie_expiration interval, p_cookie_max_age interval, p_cookie_is_essential boolean);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_custom_cors_policy(p_id text, p_origins text[], p_methods text[], p_headers text[], p_exposed_headers text[], p_allow_credentials boolean, p_allow_wildcard_subdomains boolean, p_preflight_max_age interval);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_custom_cluster_configuration(p_id text, p_load_balancing_policy text, p_passive_health_check_id text, p_active_health_check_id text, p_custom_http_client_config_id text, p_custom_http_request_config_id text, p_custom_session_affinity_id text, p_available_destinations_policy text, p_metadata hstore);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_custom_route_config(p_id text, p_max_request_body_size bigint, p_order integer, p_match jsonb, p_cluster_id text, p_metadata hstore, p_transforms_config_id text, p_timeout_policy_id text, p_cors_policy_id text, p_timeout interval);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS public.add_registered_client_application(p_id text, p_route_config_id text, p_owner_id bigint);");
        }
    }
}
