/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Makers.V20261113
{

   using System.Threading.Tasks;
   using TencentCloud.Makers.V20261113.Models;

   public class MakersClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "makers.intl.tencentcloudapi.com";
       private const string version = "2026-11-13";
       private const string sdkVersion = "SDK_NET_3.0.1456";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public MakersClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public MakersClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to bind a READY database to a project in the same site. On the next deployment, {Alias}_URL, {Alias}_PUBLISHABLE_KEY, and {Alias}_SECRET_KEY are injected by alias. The default alias is MY_PG.
        /// </summary>
        /// <param name="req"><see cref="BindDatabaseRequest"/></param>
        /// <returns><see cref="BindDatabaseResponse"/></returns>
        public Task<BindDatabaseResponse> BindDatabase(BindDatabaseRequest req)
        {
            return InternalRequestAsync<BindDatabaseResponse>(req, "BindDatabase");
        }

        /// <summary>
        /// This API is used to bind a READY database to a project in the same site. On the next deployment, {Alias}_URL, {Alias}_PUBLISHABLE_KEY, and {Alias}_SECRET_KEY are injected by alias. The default alias is MY_PG.
        /// </summary>
        /// <param name="req"><see cref="BindDatabaseRequest"/></param>
        /// <returns><see cref="BindDatabaseResponse"/></returns>
        public BindDatabaseResponse BindDatabaseSync(BindDatabaseRequest req)
        {
            return InternalRequestAsync<BindDatabaseResponse>(req, "BindDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to bind a new KV namespace under the current account and site to a live project at the same site by variable name. Old KV namespaces are not accepted. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="BindKVNamespaceToProjectRequest"/></param>
        /// <returns><see cref="BindKVNamespaceToProjectResponse"/></returns>
        public Task<BindKVNamespaceToProjectResponse> BindKVNamespaceToProject(BindKVNamespaceToProjectRequest req)
        {
            return InternalRequestAsync<BindKVNamespaceToProjectResponse>(req, "BindKVNamespaceToProject");
        }

        /// <summary>
        /// This API is used to bind a new KV namespace under the current account and site to a live project at the same site by variable name. Old KV namespaces are not accepted. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="BindKVNamespaceToProjectRequest"/></param>
        /// <returns><see cref="BindKVNamespaceToProjectResponse"/></returns>
        public BindKVNamespaceToProjectResponse BindKVNamespaceToProjectSync(BindKVNamespaceToProjectRequest req)
        {
            return InternalRequestAsync<BindKVNamespaceToProjectResponse>(req, "BindKVNamespaceToProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to ban or unban projects and domains under the specified site of the current account. Status supports Ban or Normal.
        /// </summary>
        /// <param name="req"><see cref="BlockProjectRequest"/></param>
        /// <returns><see cref="BlockProjectResponse"/></returns>
        public Task<BlockProjectResponse> BlockProject(BlockProjectRequest req)
        {
            return InternalRequestAsync<BlockProjectResponse>(req, "BlockProject");
        }

        /// <summary>
        /// This API is used to ban or unban projects and domains under the specified site of the current account. Status supports Ban or Normal.
        /// </summary>
        /// <param name="req"><see cref="BlockProjectRequest"/></param>
        /// <returns><see cref="BlockProjectResponse"/></returns>
        public BlockProjectResponse BlockProjectSync(BlockProjectRequest req)
        {
            return InternalRequestAsync<BlockProjectResponse>(req, "BlockProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to cancel a deployment in the `Pending` or `Process` state.
        /// </summary>
        /// <param name="req"><see cref="CancelDeploymentRequest"/></param>
        /// <returns><see cref="CancelDeploymentResponse"/></returns>
        public Task<CancelDeploymentResponse> CancelDeployment(CancelDeploymentRequest req)
        {
            return InternalRequestAsync<CancelDeploymentResponse>(req, "CancelDeployment");
        }

        /// <summary>
        /// This API is used to cancel a deployment in the `Pending` or `Process` state.
        /// </summary>
        /// <param name="req"><see cref="CancelDeploymentRequest"/></param>
        /// <returns><see cref="CancelDeploymentResponse"/></returns>
        public CancelDeploymentResponse CancelDeploymentSync(CancelDeploymentRequest req)
        {
            return InternalRequestAsync<CancelDeploymentResponse>(req, "CancelDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a platform-managed PostgreSQL instance. It is completed synchronously, and Status is READY on success. Use DatabaseRegion instead of the common parameter Region for the database region. You can optionally bind it to a project after it is ready.
        /// </summary>
        /// <param name="req"><see cref="CreateDatabaseRequest"/></param>
        /// <returns><see cref="CreateDatabaseResponse"/></returns>
        public Task<CreateDatabaseResponse> CreateDatabase(CreateDatabaseRequest req)
        {
            return InternalRequestAsync<CreateDatabaseResponse>(req, "CreateDatabase");
        }

        /// <summary>
        /// This API is used to create a platform-managed PostgreSQL instance. It is completed synchronously, and Status is READY on success. Use DatabaseRegion instead of the common parameter Region for the database region. You can optionally bind it to a project after it is ready.
        /// </summary>
        /// <param name="req"><see cref="CreateDatabaseRequest"/></param>
        /// <returns><see cref="CreateDatabaseResponse"/></returns>
        public CreateDatabaseResponse CreateDatabaseSync(CreateDatabaseRequest req)
        {
            return InternalRequestAsync<CreateDatabaseResponse>(req, "CreateDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a deployment. When uploading artifacts, pass `Upload` for `ViaMeta` and `Provider`, and pass the path of the uploaded object for `TempBucketPath`.
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public Task<CreateDeploymentResponse> CreateDeployment(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment");
        }

        /// <summary>
        /// This API is used to create a deployment. When uploading artifacts, pass `Upload` for `ViaMeta` and `Provider`, and pass the path of the uploaded object for `TempBucketPath`.
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public CreateDeploymentResponse CreateDeploymentSync(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a custom environment (Custom type) for a project. You can specify the environment Slug, associated Git branch, auto-deployment switch, and environment-specific environment variables. The number of custom environments is limited by the site plan, and the free plan does not support them. Branch rules cannot overlap with those of other environments in the project.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public Task<CreateEnvironmentResponse> CreateEnvironment(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment");
        }

        /// <summary>
        /// This API is used to create a custom environment (Custom type) for a project. You can specify the environment Slug, associated Git branch, auto-deployment switch, and environment-specific environment variables. The number of custom environments is limited by the site plan, and the free plan does not support them. Branch rules cannot overlap with those of other environments in the project.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public CreateEnvironmentResponse CreateEnvironmentSync(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an event subscription at a site. When events such as project deployment, project changes, and domain changes occur, notifications are pushed according to the notification method. Only one subscription can be created for each notification method at each site. For the Webhook method, you need to provide a push URL. When pushing, the WebhookToken is used by the receiver to verify the source. If it is not specified, it is automatically generated.
        /// </summary>
        /// <param name="req"><see cref="CreateEventSubscriptionsRequest"/></param>
        /// <returns><see cref="CreateEventSubscriptionsResponse"/></returns>
        public Task<CreateEventSubscriptionsResponse> CreateEventSubscriptions(CreateEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<CreateEventSubscriptionsResponse>(req, "CreateEventSubscriptions");
        }

        /// <summary>
        /// This API is used to create an event subscription at a site. When events such as project deployment, project changes, and domain changes occur, notifications are pushed according to the notification method. Only one subscription can be created for each notification method at each site. For the Webhook method, you need to provide a push URL. When pushing, the WebhookToken is used by the receiver to verify the source. If it is not specified, it is automatically generated.
        /// </summary>
        /// <param name="req"><see cref="CreateEventSubscriptionsRequest"/></param>
        /// <returns><see cref="CreateEventSubscriptionsResponse"/></returns>
        public CreateEventSubscriptionsResponse CreateEventSubscriptionsSync(CreateEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<CreateEventSubscriptionsResponse>(req, "CreateEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a new KV namespace in an explicitly specified site and return its `NamespaceId`. `NamespaceId` cannot be passed in during creation.
        /// </summary>
        /// <param name="req"><see cref="CreateKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateKVNamespaceResponse"/></returns>
        public Task<CreateKVNamespaceResponse> CreateKVNamespace(CreateKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateKVNamespaceResponse>(req, "CreateKVNamespace");
        }

        /// <summary>
        /// This API is used to create a new KV namespace in an explicitly specified site and return its `NamespaceId`. `NamespaceId` cannot be passed in during creation.
        /// </summary>
        /// <param name="req"><see cref="CreateKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateKVNamespaceResponse"/></returns>
        public CreateKVNamespaceResponse CreateKVNamespaceSync(CreateKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateKVNamespaceResponse>(req, "CreateKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a project. When uploading artifacts, pass `Upload` for `Provider` and `Custom` for `Channel`.
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public Task<CreateProjectResponse> CreateProject(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject");
        }

        /// <summary>
        /// This API is used to create a project. When uploading artifacts, pass `Upload` for `Provider` and `Custom` for `Channel`.
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public CreateProjectResponse CreateProjectSync(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to issue a sub API Token for a tenant (Type is tenant). A sub Token can only access projects with the same TenantId. A tenant can have only one sub Token. Issuing it again renews it based on the new Expired value and returns the same Token. You can delete it by TenantId using the DeleteTokens API.
        /// </summary>
        /// <param name="req"><see cref="CreateTenantTokenRequest"/></param>
        /// <returns><see cref="CreateTenantTokenResponse"/></returns>
        public Task<CreateTenantTokenResponse> CreateTenantToken(CreateTenantTokenRequest req)
        {
            return InternalRequestAsync<CreateTenantTokenResponse>(req, "CreateTenantToken");
        }

        /// <summary>
        /// This API is used to issue a sub API Token for a tenant (Type is tenant). A sub Token can only access projects with the same TenantId. A tenant can have only one sub Token. Issuing it again renews it based on the new Expired value and returns the same Token. You can delete it by TenantId using the DeleteTokens API.
        /// </summary>
        /// <param name="req"><see cref="CreateTenantTokenRequest"/></param>
        /// <returns><see cref="CreateTenantTokenResponse"/></returns>
        public CreateTenantTokenResponse CreateTenantTokenSync(CreateTenantTokenRequest req)
        {
            return InternalRequestAsync<CreateTenantTokenResponse>(req, "CreateTenantToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to bind a custom domain to a specified environment of a project.
        /// </summary>
        /// <param name="req"><see cref="CreateZoneCustomDomainRequest"/></param>
        /// <returns><see cref="CreateZoneCustomDomainResponse"/></returns>
        public Task<CreateZoneCustomDomainResponse> CreateZoneCustomDomain(CreateZoneCustomDomainRequest req)
        {
            return InternalRequestAsync<CreateZoneCustomDomainResponse>(req, "CreateZoneCustomDomain");
        }

        /// <summary>
        /// This API is used to bind a custom domain to a specified environment of a project.
        /// </summary>
        /// <param name="req"><see cref="CreateZoneCustomDomainRequest"/></param>
        /// <returns><see cref="CreateZoneCustomDomainResponse"/></returns>
        public CreateZoneCustomDomainResponse CreateZoneCustomDomainSync(CreateZoneCustomDomainRequest req)
        {
            return InternalRequestAsync<CreateZoneCustomDomainResponse>(req, "CreateZoneCustomDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a platform-managed PostgreSQL database. If the database is already in the DELETED state, the deletion succeeds directly. If it is in the MIGRATING state, the deletion is rejected.
        /// </summary>
        /// <param name="req"><see cref="DeleteDatabaseRequest"/></param>
        /// <returns><see cref="DeleteDatabaseResponse"/></returns>
        public Task<DeleteDatabaseResponse> DeleteDatabase(DeleteDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteDatabaseResponse>(req, "DeleteDatabase");
        }

        /// <summary>
        /// This API is used to delete a platform-managed PostgreSQL database. If the database is already in the DELETED state, the deletion succeeds directly. If it is in the MIGRATING state, the deletion is rejected.
        /// </summary>
        /// <param name="req"><see cref="DeleteDatabaseRequest"/></param>
        /// <returns><see cref="DeleteDatabaseResponse"/></returns>
        public DeleteDatabaseResponse DeleteDatabaseSync(DeleteDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteDatabaseResponse>(req, "DeleteDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a custom environment of a project. Built-in environments (Production and Preview) cannot be deleted. After deletion, the deployment records under this environment are moved to the Preview environment. Environment variables that apply only to this environment are deleted, and for variables shared by multiple environments, only the scope of this environment is removed.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public Task<DeleteEnvironmentResponse> DeleteEnvironment(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment");
        }

        /// <summary>
        /// This API is used to delete a custom environment of a project. Built-in environments (Production and Preview) cannot be deleted. After deletion, the deployment records under this environment are moved to the Preview environment. Environment variables that apply only to this environment are deleted, and for variables shared by multiple environments, only the scope of this environment is removed.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public DeleteEnvironmentResponse DeleteEnvironmentSync(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete event subscriptions under a site in batches. A maximum of 100 subscriptions can be deleted at a time, and duplicate IDs are automatically deduplicated. If any subscription does not exist or does not belong to the site, the entire batch is not deleted and an error is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteEventSubscriptionsResponse"/></returns>
        public Task<DeleteEventSubscriptionsResponse> DeleteEventSubscriptions(DeleteEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteEventSubscriptionsResponse>(req, "DeleteEventSubscriptions");
        }

        /// <summary>
        /// This API is used to delete event subscriptions under a site in batches. A maximum of 100 subscriptions can be deleted at a time, and duplicate IDs are automatically deduplicated. If any subscription does not exist or does not belong to the site, the entire batch is not deleted and an error is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteEventSubscriptionsResponse"/></returns>
        public DeleteEventSubscriptionsResponse DeleteEventSubscriptionsSync(DeleteEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteEventSubscriptionsResponse>(req, "DeleteEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a new KV namespace that is no longer bound to any project in a specified site. If the namespace is still bound to any project, `ResourceInUse.KVNamespaceBound` is returned, and all bindings must be removed first. The `Force` parameter is not supported, and cascading unbinding is not performed. If the namespace does not exist, an error is returned instead of treating the deletion as successful. No business fields are returned upon success.
        /// </summary>
        /// <param name="req"><see cref="DeleteKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteKVNamespaceResponse"/></returns>
        public Task<DeleteKVNamespaceResponse> DeleteKVNamespace(DeleteKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteKVNamespaceResponse>(req, "DeleteKVNamespace");
        }

        /// <summary>
        /// This API is used to delete a new KV namespace that is no longer bound to any project in a specified site. If the namespace is still bound to any project, `ResourceInUse.KVNamespaceBound` is returned, and all bindings must be removed first. The `Force` parameter is not supported, and cascading unbinding is not performed. If the namespace does not exist, an error is returned instead of treating the deletion as successful. No business fields are returned upon success.
        /// </summary>
        /// <param name="req"><see cref="DeleteKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteKVNamespaceResponse"/></returns>
        public DeleteKVNamespaceResponse DeleteKVNamespaceSync(DeleteKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteKVNamespaceResponse>(req, "DeleteKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a single record by its full key name. No business fields are returned upon success. If the key is confirmed not to exist, the operation is also considered successful. However, if the namespace does not exist, you do not have the required permissions, or a service error occurs, the operation is not considered successful.
        /// </summary>
        /// <param name="req"><see cref="DeleteKVRecordRequest"/></param>
        /// <returns><see cref="DeleteKVRecordResponse"/></returns>
        public Task<DeleteKVRecordResponse> DeleteKVRecord(DeleteKVRecordRequest req)
        {
            return InternalRequestAsync<DeleteKVRecordResponse>(req, "DeleteKVRecord");
        }

        /// <summary>
        /// This API is used to delete a single record by its full key name. No business fields are returned upon success. If the key is confirmed not to exist, the operation is also considered successful. However, if the namespace does not exist, you do not have the required permissions, or a service error occurs, the operation is not considered successful.
        /// </summary>
        /// <param name="req"><see cref="DeleteKVRecordRequest"/></param>
        /// <returns><see cref="DeleteKVRecordResponse"/></returns>
        public DeleteKVRecordResponse DeleteKVRecordSync(DeleteKVRecordRequest req)
        {
            return InternalRequestAsync<DeleteKVRecordResponse>(req, "DeleteKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete platform request middleware.
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DeletePlatformMiddlewareResponse"/></returns>
        public Task<DeletePlatformMiddlewareResponse> DeletePlatformMiddleware(DeletePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DeletePlatformMiddlewareResponse>(req, "DeletePlatformMiddleware");
        }

        /// <summary>
        /// This API is used to delete platform request middleware.
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DeletePlatformMiddlewareResponse"/></returns>
        public DeletePlatformMiddlewareResponse DeletePlatformMiddlewareSync(DeletePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DeletePlatformMiddlewareResponse>(req, "DeletePlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a project. In-progress builds prevent the deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public Task<DeleteProjectResponse> DeleteProject(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject");
        }

        /// <summary>
        /// This API is used to delete a project. In-progress builds prevent the deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public DeleteProjectResponse DeleteProjectSync(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to unbind a custom domain from a project by domain.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectCustomDomainsRequest"/></param>
        /// <returns><see cref="DeleteProjectCustomDomainsResponse"/></returns>
        public Task<DeleteProjectCustomDomainsResponse> DeleteProjectCustomDomains(DeleteProjectCustomDomainsRequest req)
        {
            return InternalRequestAsync<DeleteProjectCustomDomainsResponse>(req, "DeleteProjectCustomDomains");
        }

        /// <summary>
        /// This API is used to unbind a custom domain from a project by domain.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectCustomDomainsRequest"/></param>
        /// <returns><see cref="DeleteProjectCustomDomainsResponse"/></returns>
        public DeleteProjectCustomDomainsResponse DeleteProjectCustomDomainsSync(DeleteProjectCustomDomainsRequest req)
        {
            return InternalRequestAsync<DeleteProjectCustomDomainsResponse>(req, "DeleteProjectCustomDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete environment variables by EnvVars. Matching is performed by Id or Key. Value is required but not used for matching, and any value can be passed.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectEnvsRequest"/></param>
        /// <returns><see cref="DeleteProjectEnvsResponse"/></returns>
        public Task<DeleteProjectEnvsResponse> DeleteProjectEnvs(DeleteProjectEnvsRequest req)
        {
            return InternalRequestAsync<DeleteProjectEnvsResponse>(req, "DeleteProjectEnvs");
        }

        /// <summary>
        /// This API is used to delete environment variables by EnvVars. Matching is performed by Id or Key. Value is required but not used for matching, and any value can be passed.
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectEnvsRequest"/></param>
        /// <returns><see cref="DeleteProjectEnvsResponse"/></returns>
        public DeleteProjectEnvsResponse DeleteProjectEnvsSync(DeleteProjectEnvsRequest req)
        {
            return InternalRequestAsync<DeleteProjectEnvsResponse>(req, "DeleteProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an API token by TokenId, or revoke all sub-tokens under a tenant by TenantId. At least one of TokenIds and TenantId must be passed. If no matching token is found, FailedOperation is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteTokensRequest"/></param>
        /// <returns><see cref="DeleteTokensResponse"/></returns>
        public Task<DeleteTokensResponse> DeleteTokens(DeleteTokensRequest req)
        {
            return InternalRequestAsync<DeleteTokensResponse>(req, "DeleteTokens");
        }

        /// <summary>
        /// This API is used to delete an API token by TokenId, or revoke all sub-tokens under a tenant by TenantId. At least one of TokenIds and TenantId must be passed. If no matching token is found, FailedOperation is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteTokensRequest"/></param>
        /// <returns><see cref="DeleteTokensResponse"/></returns>
        public DeleteTokensResponse DeleteTokensSync(DeleteTokensRequest req)
        {
            return InternalRequestAsync<DeleteTokensResponse>(req, "DeleteTokens")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query site-level KPI overviews, time series charts, and project-based paginated details for Agent calls, model calls, error rates, average latency, and Token consumption.
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentMetricsByZoneRequest"/></param>
        /// <returns><see cref="DescribeAgentMetricsByZoneResponse"/></returns>
        public Task<DescribeAgentMetricsByZoneResponse> DescribeAgentMetricsByZone(DescribeAgentMetricsByZoneRequest req)
        {
            return InternalRequestAsync<DescribeAgentMetricsByZoneResponse>(req, "DescribeAgentMetricsByZone");
        }

        /// <summary>
        /// This API is used to query site-level KPI overviews, time series charts, and project-based paginated details for Agent calls, model calls, error rates, average latency, and Token consumption.
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentMetricsByZoneRequest"/></param>
        /// <returns><see cref="DescribeAgentMetricsByZoneResponse"/></returns>
        public DescribeAgentMetricsByZoneResponse DescribeAgentMetricsByZoneSync(DescribeAgentMetricsByZoneRequest req)
        {
            return InternalRequestAsync<DescribeAgentMetricsByZoneResponse>(req, "DescribeAgentMetricsByZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the read/write request counts, upstream/downstream traffic time series, and storage capacity snapshot curves of blobs under a site or a specified project.
        /// </summary>
        /// <param name="req"><see cref="DescribeBlobStatsRequest"/></param>
        /// <returns><see cref="DescribeBlobStatsResponse"/></returns>
        public Task<DescribeBlobStatsResponse> DescribeBlobStats(DescribeBlobStatsRequest req)
        {
            return InternalRequestAsync<DescribeBlobStatsResponse>(req, "DescribeBlobStats");
        }

        /// <summary>
        /// This API is used to query the read/write request counts, upstream/downstream traffic time series, and storage capacity snapshot curves of blobs under a site or a specified project.
        /// </summary>
        /// <param name="req"><see cref="DescribeBlobStatsRequest"/></param>
        /// <returns><see cref="DescribeBlobStatsResponse"/></returns>
        public DescribeBlobStatsResponse DescribeBlobStatsSync(DescribeBlobStatsRequest req)
        {
            return InternalRequestAsync<DescribeBlobStatsResponse>(req, "DescribeBlobStats")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time series data of cloud function or Agent invocations, execution duration, memory usage, resource usage, status code distribution, error rate, and Top paths.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionMetricsRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionMetricsResponse"/></returns>
        public Task<DescribeCloudFunctionMetricsResponse> DescribeCloudFunctionMetrics(DescribeCloudFunctionMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionMetricsResponse>(req, "DescribeCloudFunctionMetrics");
        }

        /// <summary>
        /// This API is used to query the time series data of cloud function or Agent invocations, execution duration, memory usage, resource usage, status code distribution, error rate, and Top paths.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionMetricsRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionMetricsResponse"/></returns>
        public DescribeCloudFunctionMetricsResponse DescribeCloudFunctionMetricsSync(DescribeCloudFunctionMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionMetricsResponse>(req, "DescribeCloudFunctionMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the total number of cloud function or Agent requests for each project under a site within a specified time range, and return up to 1,000 projects in descending order by request count.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionProjectRequestCountRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionProjectRequestCountResponse"/></returns>
        public Task<DescribeCloudFunctionProjectRequestCountResponse> DescribeCloudFunctionProjectRequestCount(DescribeCloudFunctionProjectRequestCountRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionProjectRequestCountResponse>(req, "DescribeCloudFunctionProjectRequestCount");
        }

        /// <summary>
        /// This API is used to query the total number of cloud function or Agent requests for each project under a site within a specified time range, and return up to 1,000 projects in descending order by request count.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionProjectRequestCountRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionProjectRequestCountResponse"/></returns>
        public DescribeCloudFunctionProjectRequestCountResponse DescribeCloudFunctionProjectRequestCountSync(DescribeCloudFunctionProjectRequestCountRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionProjectRequestCountResponse>(req, "DescribeCloudFunctionProjectRequestCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the COS bucket, region, target path, and temporary credentials for uploading artifacts.
        /// </summary>
        /// <param name="req"><see cref="DescribeCosTempTokenRequest"/></param>
        /// <returns><see cref="DescribeCosTempTokenResponse"/></returns>
        public Task<DescribeCosTempTokenResponse> DescribeCosTempToken(DescribeCosTempTokenRequest req)
        {
            return InternalRequestAsync<DescribeCosTempTokenResponse>(req, "DescribeCosTempToken");
        }

        /// <summary>
        /// This API is used to obtain the COS bucket, region, target path, and temporary credentials for uploading artifacts.
        /// </summary>
        /// <param name="req"><see cref="DescribeCosTempTokenRequest"/></param>
        /// <returns><see cref="DescribeCosTempTokenResponse"/></returns>
        public DescribeCosTempTokenResponse DescribeCosTempTokenSync(DescribeCosTempTokenRequest req)
        {
            return InternalRequestAsync<DescribeCosTempTokenResponse>(req, "DescribeCosTempToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list the projects bound to a library in descending order by binding time.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseBindingsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseBindingsResponse"/></returns>
        public Task<DescribeDatabaseBindingsResponse> DescribeDatabaseBindings(DescribeDatabaseBindingsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseBindingsResponse>(req, "DescribeDatabaseBindings");
        }

        /// <summary>
        /// This API is used to list the projects bound to a library in descending order by binding time.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseBindingsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseBindingsResponse"/></returns>
        public DescribeDatabaseBindingsResponse DescribeDatabaseBindingsSync(DescribeDatabaseBindingsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseBindingsResponse>(req, "DescribeDatabaseBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a single platform-managed PostgreSQL. If it does not exist or does not belong to the current account, InvalidParameter is returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseDetailRequest"/></param>
        /// <returns><see cref="DescribeDatabaseDetailResponse"/></returns>
        public Task<DescribeDatabaseDetailResponse> DescribeDatabaseDetail(DescribeDatabaseDetailRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseDetailResponse>(req, "DescribeDatabaseDetail");
        }

        /// <summary>
        /// This API is used to query a single platform-managed PostgreSQL. If it does not exist or does not belong to the current account, InvalidParameter is returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseDetailRequest"/></param>
        /// <returns><see cref="DescribeDatabaseDetailResponse"/></returns>
        public DescribeDatabaseDetailResponse DescribeDatabaseDetailSync(DescribeDatabaseDetailRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseDetailResponse>(req, "DescribeDatabaseDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list tables and views under `public`. The database must be `READY`.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public Task<DescribeDatabaseObjectsResponse> DescribeDatabaseObjects(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects");
        }

        /// <summary>
        /// This API is used to list tables and views under `public`. The database must be `READY`.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public DescribeDatabaseObjectsResponse DescribeDatabaseObjectsSync(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the account database quota. Used counts undeleted databases by AppId. Limit is determined by the input parameter Plan, and defaults to plan-free.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseQuotaRequest"/></param>
        /// <returns><see cref="DescribeDatabaseQuotaResponse"/></returns>
        public Task<DescribeDatabaseQuotaResponse> DescribeDatabaseQuota(DescribeDatabaseQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseQuotaResponse>(req, "DescribeDatabaseQuota");
        }

        /// <summary>
        /// This API is used to query the account database quota. Used counts undeleted databases by AppId. Limit is determined by the input parameter Plan, and defaults to plan-free.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseQuotaRequest"/></param>
        /// <returns><see cref="DescribeDatabaseQuotaResponse"/></returns>
        public DescribeDatabaseQuotaResponse DescribeDatabaseQuotaSync(DescribeDatabaseQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseQuotaResponse>(req, "DescribeDatabaseQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list the databases that are not deleted under the specified AppId, in descending order by creation time. If PageSize is not specified, all databases are returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public Task<DescribeDatabasesResponse> DescribeDatabases(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases");
        }

        /// <summary>
        /// This API is used to list the databases that are not deleted under the specified AppId, in descending order by creation time. If PageSize is not specified, all databases are returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public DescribeDatabasesResponse DescribeDatabasesSync(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to return the access URL of build logs.
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentLogRequest"/></param>
        /// <returns><see cref="DescribeDeploymentLogResponse"/></returns>
        public Task<DescribeDeploymentLogResponse> DescribeDeploymentLog(DescribeDeploymentLogRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentLogResponse>(req, "DescribeDeploymentLog");
        }

        /// <summary>
        /// This API is used to return the access URL of build logs.
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentLogRequest"/></param>
        /// <returns><see cref="DescribeDeploymentLogResponse"/></returns>
        public DescribeDeploymentLogResponse DescribeDeploymentLogSync(DescribeDeploymentLogRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentLogResponse>(req, "DescribeDeploymentLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the deployment records of a project.
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentsRequest"/></param>
        /// <returns><see cref="DescribeDeploymentsResponse"/></returns>
        public Task<DescribeDeploymentsResponse> DescribeDeployments(DescribeDeploymentsRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentsResponse>(req, "DescribeDeployments");
        }

        /// <summary>
        /// This API is used to query the deployment records of a project.
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentsRequest"/></param>
        /// <returns><see cref="DescribeDeploymentsResponse"/></returns>
        public DescribeDeploymentsResponse DescribeDeploymentsSync(DescribeDeploymentsRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentsResponse>(req, "DescribeDeployments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query environments in a project, including the built-in Production and Preview environments and custom environments.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public Task<DescribeEnvironmentsResponse> DescribeEnvironments(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments");
        }

        /// <summary>
        /// This API is used to query environments in a project, including the built-in Production and Preview environments and custom environments.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public DescribeEnvironmentsResponse DescribeEnvironmentsSync(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to paginate event subscriptions under a site. It supports filtering by project, event type, notification method, and enablement status, and returns results in ascending order by subscription ID.
        /// </summary>
        /// <param name="req"><see cref="DescribeEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeEventSubscriptionsResponse"/></returns>
        public Task<DescribeEventSubscriptionsResponse> DescribeEventSubscriptions(DescribeEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeEventSubscriptionsResponse>(req, "DescribeEventSubscriptions");
        }

        /// <summary>
        /// This API is used to paginate event subscriptions under a site. It supports filtering by project, event type, notification method, and enablement status, and returns results in ascending order by subscription ID.
        /// </summary>
        /// <param name="req"><see cref="DescribeEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeEventSubscriptionsResponse"/></returns>
        public DescribeEventSubscriptionsResponse DescribeEventSubscriptionsSync(DescribeEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeEventSubscriptionsResponse>(req, "DescribeEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the new KV project bindings of the current account in a specified site. If all filter conditions are omitted, all new KV bindings of the site are listed. If both NamespaceId and ProjectId are passed in, the intersection is returned. When querying by ProjectId, project validation may return ResourceNotFound.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVBindingsRequest"/></param>
        /// <returns><see cref="DescribeKVBindingsResponse"/></returns>
        public Task<DescribeKVBindingsResponse> DescribeKVBindings(DescribeKVBindingsRequest req)
        {
            return InternalRequestAsync<DescribeKVBindingsResponse>(req, "DescribeKVBindings");
        }

        /// <summary>
        /// This API is used to query the new KV project bindings of the current account in a specified site. If all filter conditions are omitted, all new KV bindings of the site are listed. If both NamespaceId and ProjectId are passed in, the intersection is returned. When querying by ProjectId, project validation may return ResourceNotFound.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVBindingsRequest"/></param>
        /// <returns><see cref="DescribeKVBindingsResponse"/></returns>
        public DescribeKVBindingsResponse DescribeKVBindingsSync(DescribeKVBindingsRequest req)
        {
            return InternalRequestAsync<DescribeKVBindingsResponse>(req, "DescribeKVBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list key names by page in a specified namespace, with optional prefix filtering. It does not return values. Stop paging when NextCursor is an empty string.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVKeysRequest"/></param>
        /// <returns><see cref="DescribeKVKeysResponse"/></returns>
        public Task<DescribeKVKeysResponse> DescribeKVKeys(DescribeKVKeysRequest req)
        {
            return InternalRequestAsync<DescribeKVKeysResponse>(req, "DescribeKVKeys");
        }

        /// <summary>
        /// This API is used to list key names by page in a specified namespace, with optional prefix filtering. It does not return values. Stop paging when NextCursor is an empty string.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVKeysRequest"/></param>
        /// <returns><see cref="DescribeKVKeysResponse"/></returns>
        public DescribeKVKeysResponse DescribeKVKeysSync(DescribeKVKeysRequest req)
        {
            return InternalRequestAsync<DescribeKVKeysResponse>(req, "DescribeKVKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the new KV namespaces of the current account under a specified site. If all filters are omitted, all new KV namespaces under the site are listed. If both NamespaceId and Name are specified, the intersection is returned. Name must be an exact match, and LIKE fuzzy matching is not supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeKVNamespacesResponse"/></returns>
        public Task<DescribeKVNamespacesResponse> DescribeKVNamespaces(DescribeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeKVNamespacesResponse>(req, "DescribeKVNamespaces");
        }

        /// <summary>
        /// This API is used to query the new KV namespaces of the current account under a specified site. If all filters are omitted, all new KV namespaces under the site are listed. If both NamespaceId and Name are specified, the intersection is returned. Name must be an exact match, and LIKE fuzzy matching is not supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeKVNamespacesResponse"/></returns>
        public DescribeKVNamespacesResponse DescribeKVNamespacesSync(DescribeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeKVNamespacesResponse>(req, "DescribeKVNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to read a single record by its full key name. Found=false and Value=null are returned only when the key is confirmed not to exist. A lack of permissions, a nonexistent namespace, or a service error is not considered a missing key.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVRecordRequest"/></param>
        /// <returns><see cref="DescribeKVRecordResponse"/></returns>
        public Task<DescribeKVRecordResponse> DescribeKVRecord(DescribeKVRecordRequest req)
        {
            return InternalRequestAsync<DescribeKVRecordResponse>(req, "DescribeKVRecord");
        }

        /// <summary>
        /// This API is used to read a single record by its full key name. Found=false and Value=null are returned only when the key is confirmed not to exist. A lack of permissions, a nonexistent namespace, or a service error is not considered a missing key.
        /// </summary>
        /// <param name="req"><see cref="DescribeKVRecordRequest"/></param>
        /// <returns><see cref="DescribeKVRecordResponse"/></returns>
        public DescribeKVRecordResponse DescribeKVRecordSync(DescribeKVRecordRequest req)
        {
            return InternalRequestAsync<DescribeKVRecordResponse>(req, "DescribeKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query platform request middleware.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareResponse"/></returns>
        public Task<DescribePlatformMiddlewareResponse> DescribePlatformMiddleware(DescribePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareResponse>(req, "DescribePlatformMiddleware");
        }

        /// <summary>
        /// This API is used to query platform request middleware.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareResponse"/></returns>
        public DescribePlatformMiddlewareResponse DescribePlatformMiddlewareSync(DescribePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareResponse>(req, "DescribePlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of environment variables of the platform request middleware in a specified workspace (site), in reverse chronological order by creation time. For encrypted variables, the Value is always returned as an empty string. Environment variables are injected into the env of fetch(request, env, ctx), with a maximum of 64 variables.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareEnvsResponse"/></returns>
        public Task<DescribePlatformMiddlewareEnvsResponse> DescribePlatformMiddlewareEnvs(DescribePlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareEnvsResponse>(req, "DescribePlatformMiddlewareEnvs");
        }

        /// <summary>
        /// This API is used to query the list of environment variables of the platform request middleware in a specified workspace (site), in reverse chronological order by creation time. For encrypted variables, the Value is always returned as an empty string. Environment variables are injected into the env of fetch(request, env, ctx), with a maximum of 64 variables.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareEnvsResponse"/></returns>
        public DescribePlatformMiddlewareEnvsResponse DescribePlatformMiddlewareEnvsSync(DescribePlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareEnvsResponse>(req, "DescribePlatformMiddlewareEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the KV namespace binding list of the platform request middleware in a specified workspace (site). The bound variable names are injected into the runtime as global variables with the js_binding prefix for middleware scripts to call KV methods. The NamespaceId is the OeKvNsId used in other KV APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareKvBindsResponse"/></returns>
        public Task<DescribePlatformMiddlewareKvBindsResponse> DescribePlatformMiddlewareKvBinds(DescribePlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareKvBindsResponse>(req, "DescribePlatformMiddlewareKvBinds");
        }

        /// <summary>
        /// This API is used to query the KV namespace binding list of the platform request middleware in a specified workspace (site). The bound variable names are injected into the runtime as global variables with the js_binding prefix for middleware scripts to call KV methods. The NamespaceId is the OeKvNsId used in other KV APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareKvBindsResponse"/></returns>
        public DescribePlatformMiddlewareKvBindsResponse DescribePlatformMiddlewareKvBindsSync(DescribePlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareKvBindsResponse>(req, "DescribePlatformMiddlewareKvBinds")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the upload Token for platform middleware.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareTokenRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareTokenResponse"/></returns>
        public Task<DescribePlatformMiddlewareTokenResponse> DescribePlatformMiddlewareToken(DescribePlatformMiddlewareTokenRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareTokenResponse>(req, "DescribePlatformMiddlewareToken");
        }

        /// <summary>
        /// This API is used to query the upload Token for platform middleware.
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareTokenRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareTokenResponse"/></returns>
        public DescribePlatformMiddlewareTokenResponse DescribePlatformMiddlewareTokenSync(DescribePlatformMiddlewareTokenRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareTokenResponse>(req, "DescribePlatformMiddlewareToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list the libraries bound to a project in descending order by binding time. Deleted libraries are not displayed.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectDatabasesRequest"/></param>
        /// <returns><see cref="DescribeProjectDatabasesResponse"/></returns>
        public Task<DescribeProjectDatabasesResponse> DescribeProjectDatabases(DescribeProjectDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeProjectDatabasesResponse>(req, "DescribeProjectDatabases");
        }

        /// <summary>
        /// This API is used to list the libraries bound to a project in descending order by binding time. Deleted libraries are not displayed.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectDatabasesRequest"/></param>
        /// <returns><see cref="DescribeProjectDatabasesResponse"/></returns>
        public DescribeProjectDatabasesResponse DescribeProjectDatabasesSync(DescribeProjectDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeProjectDatabasesResponse>(req, "DescribeProjectDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query project environment variables. If `Env` is not passed in, variables in all scopes are returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectEnvsRequest"/></param>
        /// <returns><see cref="DescribeProjectEnvsResponse"/></returns>
        public Task<DescribeProjectEnvsResponse> DescribeProjectEnvs(DescribeProjectEnvsRequest req)
        {
            return InternalRequestAsync<DescribeProjectEnvsResponse>(req, "DescribeProjectEnvs");
        }

        /// <summary>
        /// This API is used to query project environment variables. If `Env` is not passed in, variables in all scopes are returned.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectEnvsRequest"/></param>
        /// <returns><see cref="DescribeProjectEnvsResponse"/></returns>
        public DescribeProjectEnvsResponse DescribeProjectEnvsSync(DescribeProjectEnvsRequest req)
        {
            return InternalRequestAsync<DescribeProjectEnvsResponse>(req, "DescribeProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query projects under a site by page. Offset is the page offset, and the backend skips Offset * Limit items.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public Task<DescribeProjectsResponse> DescribeProjects(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects");
        }

        /// <summary>
        /// This API is used to query projects under a site by page. Offset is the page offset, and the backend skips Offset * Limit items.
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public DescribeProjectsResponse DescribeProjectsSync(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the execution count, CPU time, wall-clock time, and percentile time series data of edge functions under a site or project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public Task<DescribeTimingFunctionAnalysisDataResponse> DescribeTimingFunctionAnalysisData(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData");
        }

        /// <summary>
        /// This API is used to query the execution count, CPU time, wall-clock time, and percentile time series data of edge functions under a site or project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public DescribeTimingFunctionAnalysisDataResponse DescribeTimingFunctionAnalysisDataSync(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the three time series curves of total requests, successful executions, and abnormal executions of edge functions under a site or project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionRequestCountDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionRequestCountDataResponse"/></returns>
        public Task<DescribeTimingFunctionRequestCountDataResponse> DescribeTimingFunctionRequestCountData(DescribeTimingFunctionRequestCountDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionRequestCountDataResponse>(req, "DescribeTimingFunctionRequestCountData");
        }

        /// <summary>
        /// This API is used to query the three time series curves of total requests, successful executions, and abnormal executions of edge functions under a site or project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionRequestCountDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionRequestCountDataResponse"/></returns>
        public DescribeTimingFunctionRequestCountDataResponse DescribeTimingFunctionRequestCountDataSync(DescribeTimingFunctionRequestCountDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionRequestCountDataResponse>(req, "DescribeTimingFunctionRequestCountData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time series curves of L7 status code request counts for the five categories 1XX, 2XX, 3XX, 4XX, and 5XX under a site or a specified project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7StatusCategoryDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7StatusCategoryDataResponse"/></returns>
        public Task<DescribeTimingL7StatusCategoryDataResponse> DescribeTimingL7StatusCategoryData(DescribeTimingL7StatusCategoryDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7StatusCategoryDataResponse>(req, "DescribeTimingL7StatusCategoryData");
        }

        /// <summary>
        /// This API is used to query the time series curves of L7 status code request counts for the five categories 1XX, 2XX, 3XX, 4XX, and 5XX under a site or a specified project.
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7StatusCategoryDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7StatusCategoryDataResponse"/></returns>
        public DescribeTimingL7StatusCategoryDataResponse DescribeTimingL7StatusCategoryDataSync(DescribeTimingL7StatusCategoryDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7StatusCategoryDataResponse>(req, "DescribeTimingL7StatusCategoryData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the custom domain names and preset domain names of a project under a site.
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomDomainsRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomDomainsResponse"/></returns>
        public Task<DescribeZoneCustomDomainsResponse> DescribeZoneCustomDomains(DescribeZoneCustomDomainsRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomDomainsResponse>(req, "DescribeZoneCustomDomains");
        }

        /// <summary>
        /// This API is used to query the custom domain names and preset domain names of a project under a site.
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomDomainsRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomDomainsResponse"/></returns>
        public DescribeZoneCustomDomainsResponse DescribeZoneCustomDomainsSync(DescribeZoneCustomDomainsRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomDomainsResponse>(req, "DescribeZoneCustomDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query Makers site-level L7 access time series data (traffic, requests, and bandwidth). The usage of wildcard domains and non-wildcard domains is automatically merged in the backend.
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeZoneL7AnalysisDataResponse"/></returns>
        public Task<DescribeZoneL7AnalysisDataResponse> DescribeZoneL7AnalysisData(DescribeZoneL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeZoneL7AnalysisDataResponse>(req, "DescribeZoneL7AnalysisData");
        }

        /// <summary>
        /// This API is used to query Makers site-level L7 access time series data (traffic, requests, and bandwidth). The usage of wildcard domains and non-wildcard domains is automatically merged in the backend.
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeZoneL7AnalysisDataResponse"/></returns>
        public DescribeZoneL7AnalysisDataResponse DescribeZoneL7AnalysisDataSync(DescribeZoneL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeZoneL7AnalysisDataResponse>(req, "DescribeZoneL7AnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to perform PostgreSQL database management operations through the customer's own admin account.
        /// </summary>
        /// <param name="req"><see cref="ExecuteDatabaseStatementRequest"/></param>
        /// <returns><see cref="ExecuteDatabaseStatementResponse"/></returns>
        public Task<ExecuteDatabaseStatementResponse> ExecuteDatabaseStatement(ExecuteDatabaseStatementRequest req)
        {
            return InternalRequestAsync<ExecuteDatabaseStatementResponse>(req, "ExecuteDatabaseStatement");
        }

        /// <summary>
        /// This API is used to perform PostgreSQL database management operations through the customer's own admin account.
        /// </summary>
        /// <param name="req"><see cref="ExecuteDatabaseStatementRequest"/></param>
        /// <returns><see cref="ExecuteDatabaseStatementResponse"/></returns>
        public ExecuteDatabaseStatementResponse ExecuteDatabaseStatementSync(ExecuteDatabaseStatementRequest req)
        {
            return InternalRequestAsync<ExecuteDatabaseStatementResponse>(req, "ExecuteDatabaseStatement")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the alias of an existing binding. If the alias remains unchanged, the operation succeeds directly. If the binding does not exist, `ResourceNotFound` is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseBindingRequest"/></param>
        /// <returns><see cref="ModifyDatabaseBindingResponse"/></returns>
        public Task<ModifyDatabaseBindingResponse> ModifyDatabaseBinding(ModifyDatabaseBindingRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseBindingResponse>(req, "ModifyDatabaseBinding");
        }

        /// <summary>
        /// This API is used to modify the alias of an existing binding. If the alias remains unchanged, the operation succeeds directly. If the binding does not exist, `ResourceNotFound` is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseBindingRequest"/></param>
        /// <returns><see cref="ModifyDatabaseBindingResponse"/></returns>
        public ModifyDatabaseBindingResponse ModifyDatabaseBindingSync(ModifyDatabaseBindingRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseBindingResponse>(req, "ModifyDatabaseBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the HTTP configuration of a domain name, including IPv6, HTTP/2, OCSP stapling, forced HTTPS redirect, and HSTS. Configuration items that are not passed in remain unchanged.
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainHttpConfigRequest"/></param>
        /// <returns><see cref="ModifyDomainHttpConfigResponse"/></returns>
        public Task<ModifyDomainHttpConfigResponse> ModifyDomainHttpConfig(ModifyDomainHttpConfigRequest req)
        {
            return InternalRequestAsync<ModifyDomainHttpConfigResponse>(req, "ModifyDomainHttpConfig");
        }

        /// <summary>
        /// This API is used to modify the HTTP configuration of a domain name, including IPv6, HTTP/2, OCSP stapling, forced HTTPS redirect, and HSTS. Configuration items that are not passed in remain unchanged.
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainHttpConfigRequest"/></param>
        /// <returns><see cref="ModifyDomainHttpConfigResponse"/></returns>
        public ModifyDomainHttpConfigResponse ModifyDomainHttpConfigSync(ModifyDomainHttpConfigRequest req)
        {
            return InternalRequestAsync<ModifyDomainHttpConfigResponse>(req, "ModifyDomainHttpConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the name, associated branch, auto-deployment switch, or environment-specific environment variables of a project environment. The environment is located by `ProjectId` + `Slug`, and `Slug` cannot be modified. The names of built-in environments (`Production` and `Preview`) cannot be modified. `Production` is always automatically deployed, and `AutoDeploy` does not take effect for it. When `EnvVars` is passed in, all environment variables visible in this environment are replaced.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentResponse"/></returns>
        public Task<ModifyEnvironmentResponse> ModifyEnvironment(ModifyEnvironmentRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentResponse>(req, "ModifyEnvironment");
        }

        /// <summary>
        /// This API is used to modify the name, associated branch, auto-deployment switch, or environment-specific environment variables of a project environment. The environment is located by `ProjectId` + `Slug`, and `Slug` cannot be modified. The names of built-in environments (`Production` and `Preview`) cannot be modified. `Production` is always automatically deployed, and `AutoDeploy` does not take effect for it. When `EnvVars` is passed in, all environment variables visible in this environment are replaced.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentResponse"/></returns>
        public ModifyEnvironmentResponse ModifyEnvironmentSync(ModifyEnvironmentRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentResponse>(req, "ModifyEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the project scope, event types, push URL, authentication Token, or enablement status of an existing event subscription under a site. The subscription is located by SubscriptionId, and the notification method cannot be modified. Fields that are not passed in remain unchanged. If ProjectIds or EventTypes are passed in, they are replaced as a whole. At least one modifiable field must be passed in.
        /// </summary>
        /// <param name="req"><see cref="ModifyEventSubscriptionsRequest"/></param>
        /// <returns><see cref="ModifyEventSubscriptionsResponse"/></returns>
        public Task<ModifyEventSubscriptionsResponse> ModifyEventSubscriptions(ModifyEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<ModifyEventSubscriptionsResponse>(req, "ModifyEventSubscriptions");
        }

        /// <summary>
        /// This API is used to modify the project scope, event types, push URL, authentication Token, or enablement status of an existing event subscription under a site. The subscription is located by SubscriptionId, and the notification method cannot be modified. Fields that are not passed in remain unchanged. If ProjectIds or EventTypes are passed in, they are replaced as a whole. At least one modifiable field must be passed in.
        /// </summary>
        /// <param name="req"><see cref="ModifyEventSubscriptionsRequest"/></param>
        /// <returns><see cref="ModifyEventSubscriptionsResponse"/></returns>
        public ModifyEventSubscriptionsResponse ModifyEventSubscriptionsSync(ModifyEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<ModifyEventSubscriptionsResponse>(req, "ModifyEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify platform request middleware.
        /// This API cannot be used to directly upload files or code content. The correct steps are as follows:
        /// 
        /// 1. Use DescribePlatformMiddlewareToken to query the Tencent Cloud COS temporary key.
        /// 2. Use the temporary key obtained in step 1 to upload the middleware content to the platform COS bucket.
        /// 3. Call this API and pass in the SourceKey and FileName returned by DescribePlatformMiddlewareToken.
        /// 
        /// Otherwise, this API reports an error.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareResponse"/></returns>
        public Task<ModifyPlatformMiddlewareResponse> ModifyPlatformMiddleware(ModifyPlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareResponse>(req, "ModifyPlatformMiddleware");
        }

        /// <summary>
        /// This API is used to modify platform request middleware.
        /// This API cannot be used to directly upload files or code content. The correct steps are as follows:
        /// 
        /// 1. Use DescribePlatformMiddlewareToken to query the Tencent Cloud COS temporary key.
        /// 2. Use the temporary key obtained in step 1 to upload the middleware content to the platform COS bucket.
        /// 3. Call this API and pass in the SourceKey and FileName returned by DescribePlatformMiddlewareToken.
        /// 
        /// Otherwise, this API reports an error.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareResponse"/></returns>
        public ModifyPlatformMiddlewareResponse ModifyPlatformMiddlewareSync(ModifyPlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareResponse>(req, "ModifyPlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to fully overwrite the environment variables of the platform request middleware for the site based on the complete target list, with a maximum of 64 items. Variables that are not passed in will be deleted. After a successful save, if the middleware has been published, the original text will be re-read from COS and the js_mod will be recompiled and delivered, without refreshing the wildcard domain. On success, the same Envs structure as the query API is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareEnvsResponse"/></returns>
        public Task<ModifyPlatformMiddlewareEnvsResponse> ModifyPlatformMiddlewareEnvs(ModifyPlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareEnvsResponse>(req, "ModifyPlatformMiddlewareEnvs");
        }

        /// <summary>
        /// This API is used to fully overwrite the environment variables of the platform request middleware for the site based on the complete target list, with a maximum of 64 items. Variables that are not passed in will be deleted. After a successful save, if the middleware has been published, the original text will be re-read from COS and the js_mod will be recompiled and delivered, without refreshing the wildcard domain. On success, the same Envs structure as the query API is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareEnvsResponse"/></returns>
        public ModifyPlatformMiddlewareEnvsResponse ModifyPlatformMiddlewareEnvsSync(ModifyPlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareEnvsResponse>(req, "ModifyPlatformMiddlewareEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to fully overwrite the KV bindings of the platform request middleware for the site based on the complete target list, and refresh all platform wildcard domains of the site. Pass an empty array to clear all bindings. A namespace can be bound only once in the same site, and variable names cannot be duplicated.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareKvBindsResponse"/></returns>
        public Task<ModifyPlatformMiddlewareKvBindsResponse> ModifyPlatformMiddlewareKvBinds(ModifyPlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareKvBindsResponse>(req, "ModifyPlatformMiddlewareKvBinds");
        }

        /// <summary>
        /// This API is used to fully overwrite the KV bindings of the platform request middleware for the site based on the complete target list, and refresh all platform wildcard domains of the site. Pass an empty array to clear all bindings. A namespace can be bound only once in the same site, and variable names cannot be duplicated.
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareKvBindsResponse"/></returns>
        public ModifyPlatformMiddlewareKvBindsResponse ModifyPlatformMiddlewareKvBindsSync(ModifyPlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareKvBindsResponse>(req, "ModifyPlatformMiddlewareKvBinds")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the project name and build configuration. Fields that are not passed retain their original values.
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public Task<ModifyProjectResponse> ModifyProject(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject");
        }

        /// <summary>
        /// This API is used to modify the project name and build configuration. Fields that are not passed retain their original values.
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public ModifyProjectResponse ModifyProjectSync(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to write environment variables based on the passed-in `EnvVars`.
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectEnvsRequest"/></param>
        /// <returns><see cref="ModifyProjectEnvsResponse"/></returns>
        public Task<ModifyProjectEnvsResponse> ModifyProjectEnvs(ModifyProjectEnvsRequest req)
        {
            return InternalRequestAsync<ModifyProjectEnvsResponse>(req, "ModifyProjectEnvs");
        }

        /// <summary>
        /// This API is used to write environment variables based on the passed-in `EnvVars`.
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectEnvsRequest"/></param>
        /// <returns><see cref="ModifyProjectEnvsResponse"/></returns>
        public ModifyProjectEnvsResponse ModifyProjectEnvsSync(ModifyProjectEnvsRequest req)
        {
            return InternalRequestAsync<ModifyProjectEnvsResponse>(req, "ModifyProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to switch a bound custom domain to another environment.
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomDomainEnvRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomDomainEnvResponse"/></returns>
        public Task<ModifyZoneCustomDomainEnvResponse> ModifyZoneCustomDomainEnv(ModifyZoneCustomDomainEnvRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomDomainEnvResponse>(req, "ModifyZoneCustomDomainEnv");
        }

        /// <summary>
        /// This API is used to switch a bound custom domain to another environment.
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomDomainEnvRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomDomainEnvResponse"/></returns>
        public ModifyZoneCustomDomainEnvResponse ModifyZoneCustomDomainEnvSync(ModifyZoneCustomDomainEnvRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomDomainEnvResponse>(req, "ModifyZoneCustomDomainEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to write a single text record. If the key already exists, its value is overwritten. Setting an expiration time is not supported. Storage capacity limits only block writes. If the write operation quota is also reached, LimitExceeded.CreateKvStorageQuotaExceeded is returned first. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="PutKVRecordRequest"/></param>
        /// <returns><see cref="PutKVRecordResponse"/></returns>
        public Task<PutKVRecordResponse> PutKVRecord(PutKVRecordRequest req)
        {
            return InternalRequestAsync<PutKVRecordResponse>(req, "PutKVRecord");
        }

        /// <summary>
        /// This API is used to write a single text record. If the key already exists, its value is overwritten. Setting an expiration time is not supported. Storage capacity limits only block writes. If the write operation quota is also reached, LimitExceeded.CreateKvStorageQuotaExceeded is returned first. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="PutKVRecordRequest"/></param>
        /// <returns><see cref="PutKVRecordResponse"/></returns>
        public PutKVRecordResponse PutKVRecordSync(PutKVRecordRequest req)
        {
            return InternalRequestAsync<PutKVRecordResponse>(req, "PutKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to deliver the pk_, sk_, and URL of the Data API. The database must be READY. Scope only accepts authenticator. The database password is not returned.
        /// </summary>
        /// <param name="req"><see cref="RevealDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RevealDatabaseCredentialResponse"/></returns>
        public Task<RevealDatabaseCredentialResponse> RevealDatabaseCredential(RevealDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RevealDatabaseCredentialResponse>(req, "RevealDatabaseCredential");
        }

        /// <summary>
        /// This API is used to deliver the pk_, sk_, and URL of the Data API. The database must be READY. Scope only accepts authenticator. The database password is not returned.
        /// </summary>
        /// <param name="req"><see cref="RevealDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RevealDatabaseCredentialResponse"/></returns>
        public RevealDatabaseCredentialResponse RevealDatabaseCredentialSync(RevealDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RevealDatabaseCredentialResponse>(req, "RevealDatabaseCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to switch the production environment to a specified historical deployment. The preset domain and the Production custom domain point to it, and it is set as the current production version. You can only switch to a deployment whose Env is Production and Status is Success. Otherwise, ResourceNotFound is returned.
        /// </summary>
        /// <param name="req"><see cref="RevertDeploymentRequest"/></param>
        /// <returns><see cref="RevertDeploymentResponse"/></returns>
        public Task<RevertDeploymentResponse> RevertDeployment(RevertDeploymentRequest req)
        {
            return InternalRequestAsync<RevertDeploymentResponse>(req, "RevertDeployment");
        }

        /// <summary>
        /// This API is used to switch the production environment to a specified historical deployment. The preset domain and the Production custom domain point to it, and it is set as the current production version. You can only switch to a deployment whose Env is Production and Status is Success. Otherwise, ResourceNotFound is returned.
        /// </summary>
        /// <param name="req"><see cref="RevertDeploymentRequest"/></param>
        /// <returns><see cref="RevertDeploymentResponse"/></returns>
        public RevertDeploymentResponse RevertDeploymentSync(RevertDeploymentRequest req)
        {
            return InternalRequestAsync<RevertDeploymentResponse>(req, "RevertDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update the key information `PUBLISHABLE_KEY` and `SECRET_KEY`. The old keys become invalid immediately after the update. The project needs to be redeployed to use the new keys, and access will be interrupted during the process.
        /// </summary>
        /// <param name="req"><see cref="RotateDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RotateDatabaseCredentialResponse"/></returns>
        public Task<RotateDatabaseCredentialResponse> RotateDatabaseCredential(RotateDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RotateDatabaseCredentialResponse>(req, "RotateDatabaseCredential");
        }

        /// <summary>
        /// This API is used to update the key information `PUBLISHABLE_KEY` and `SECRET_KEY`. The old keys become invalid immediately after the update. The project needs to be redeployed to use the new keys, and access will be interrupted during the process.
        /// </summary>
        /// <param name="req"><see cref="RotateDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RotateDatabaseCredentialResponse"/></returns>
        public RotateDatabaseCredentialResponse RotateDatabaseCredentialSync(RotateDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RotateDatabaseCredentialResponse>(req, "RotateDatabaseCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a binding between a database and a project. It does not delete the database or the project. If the binding does not exist, ResourceNotFound is returned.
        /// </summary>
        /// <param name="req"><see cref="UnbindDatabaseRequest"/></param>
        /// <returns><see cref="UnbindDatabaseResponse"/></returns>
        public Task<UnbindDatabaseResponse> UnbindDatabase(UnbindDatabaseRequest req)
        {
            return InternalRequestAsync<UnbindDatabaseResponse>(req, "UnbindDatabase");
        }

        /// <summary>
        /// This API is used to delete a binding between a database and a project. It does not delete the database or the project. If the binding does not exist, ResourceNotFound is returned.
        /// </summary>
        /// <param name="req"><see cref="UnbindDatabaseRequest"/></param>
        /// <returns><see cref="UnbindDatabaseResponse"/></returns>
        public UnbindDatabaseResponse UnbindDatabaseSync(UnbindDatabaseRequest req)
        {
            return InternalRequestAsync<UnbindDatabaseResponse>(req, "UnbindDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to unbind a new KV namespace from a project under a specified site. If both are still valid, repeated unbinding succeeds even if the binding no longer exists. Project validation may return ResourceNotFound. Unbinding only modifies the management plane configuration and does not revoke access rights of deployed versions in real time. The change takes effect only after the original deployment is redeployed or the related configuration is refreshed. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="UnbindKVNamespaceFromProjectRequest"/></param>
        /// <returns><see cref="UnbindKVNamespaceFromProjectResponse"/></returns>
        public Task<UnbindKVNamespaceFromProjectResponse> UnbindKVNamespaceFromProject(UnbindKVNamespaceFromProjectRequest req)
        {
            return InternalRequestAsync<UnbindKVNamespaceFromProjectResponse>(req, "UnbindKVNamespaceFromProject");
        }

        /// <summary>
        /// This API is used to unbind a new KV namespace from a project under a specified site. If both are still valid, repeated unbinding succeeds even if the binding no longer exists. Project validation may return ResourceNotFound. Unbinding only modifies the management plane configuration and does not revoke access rights of deployed versions in real time. The change takes effect only after the original deployment is redeployed or the related configuration is refreshed. No business fields are returned on success.
        /// </summary>
        /// <param name="req"><see cref="UnbindKVNamespaceFromProjectRequest"/></param>
        /// <returns><see cref="UnbindKVNamespaceFromProjectResponse"/></returns>
        public UnbindKVNamespaceFromProjectResponse UnbindKVNamespaceFromProjectSync(UnbindKVNamespaceFromProjectRequest req)
        {
            return InternalRequestAsync<UnbindKVNamespaceFromProjectResponse>(req, "UnbindKVNamespaceFromProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
