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

namespace TencentCloud.Databuddy.V20260715
{

   using System.Threading.Tasks;
   using TencentCloud.Databuddy.V20260715.Models;

   public class DatabuddyClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "databuddy.intl.tencentcloudapi.com";
       private const string version = "2026-07-15";
       private const string sdkVersion = "SDK_NET_3.0.1446";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public DatabuddyClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public DatabuddyClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to add a console user. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="AddConsoleUsersRequest"/></param>
        /// <returns><see cref="AddConsoleUsersResponse"/></returns>
        public Task<AddConsoleUsersResponse> AddConsoleUsers(AddConsoleUsersRequest req)
        {
            return InternalRequestAsync<AddConsoleUsersResponse>(req, "AddConsoleUsers");
        }

        /// <summary>
        /// This API is used to add a console user. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="AddConsoleUsersRequest"/></param>
        /// <returns><see cref="AddConsoleUsersResponse"/></returns>
        public AddConsoleUsersResponse AddConsoleUsersSync(AddConsoleUsersRequest req)
        {
            return InternalRequestAsync<AddConsoleUsersResponse>(req, "AddConsoleUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to add a workspace user group.
        /// </summary>
        /// <param name="req"><see cref="AddWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="AddWorkspaceGroupsResponse"/></returns>
        public Task<AddWorkspaceGroupsResponse> AddWorkspaceGroups(AddWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<AddWorkspaceGroupsResponse>(req, "AddWorkspaceGroups");
        }

        /// <summary>
        /// This API is used to add a workspace user group.
        /// </summary>
        /// <param name="req"><see cref="AddWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="AddWorkspaceGroupsResponse"/></returns>
        public AddWorkspaceGroupsResponse AddWorkspaceGroupsSync(AddWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<AddWorkspaceGroupsResponse>(req, "AddWorkspaceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create user groups.
        /// </summary>
        /// <param name="req"><see cref="AddWorkspaceUsersRequest"/></param>
        /// <returns><see cref="AddWorkspaceUsersResponse"/></returns>
        public Task<AddWorkspaceUsersResponse> AddWorkspaceUsers(AddWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<AddWorkspaceUsersResponse>(req, "AddWorkspaceUsers");
        }

        /// <summary>
        /// This API is used to create user groups.
        /// </summary>
        /// <param name="req"><see cref="AddWorkspaceUsersRequest"/></param>
        /// <returns><see cref="AddWorkspaceUsersResponse"/></returns>
        public AddWorkspaceUsersResponse AddWorkspaceUsersSync(AddWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<AddWorkspaceUsersResponse>(req, "AddWorkspaceUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to tag multiple assets in batches, process them independently by asset dimension, and support simultaneous updates of asset-level tags and field-level tags.
        /// </summary>
        /// <param name="req"><see cref="BatchAttachAssetTagRequest"/></param>
        /// <returns><see cref="BatchAttachAssetTagResponse"/></returns>
        public Task<BatchAttachAssetTagResponse> BatchAttachAssetTag(BatchAttachAssetTagRequest req)
        {
            return InternalRequestAsync<BatchAttachAssetTagResponse>(req, "BatchAttachAssetTag");
        }

        /// <summary>
        /// This API is used to tag multiple assets in batches, process them independently by asset dimension, and support simultaneous updates of asset-level tags and field-level tags.
        /// </summary>
        /// <param name="req"><see cref="BatchAttachAssetTagRequest"/></param>
        /// <returns><see cref="BatchAttachAssetTagResponse"/></returns>
        public BatchAttachAssetTagResponse BatchAttachAssetTagSync(BatchAttachAssetTagRequest req)
        {
            return InternalRequestAsync<BatchAttachAssetTagResponse>(req, "BatchAttachAssetTag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an analysis space and bind four types of resources: TABLE, SEMANTIC_MODEL, ENTITY, and LOGICAL_VIEW. The backend validates the format of ResourceId and the validity of upstream resources by resource type. If the creation succeeds, AnalysisSpaceId is returned.
        /// </summary>
        /// <param name="req"><see cref="CreateAnalysisSpaceRequest"/></param>
        /// <returns><see cref="CreateAnalysisSpaceResponse"/></returns>
        public Task<CreateAnalysisSpaceResponse> CreateAnalysisSpace(CreateAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<CreateAnalysisSpaceResponse>(req, "CreateAnalysisSpace");
        }

        /// <summary>
        /// This API is used to create an analysis space and bind four types of resources: TABLE, SEMANTIC_MODEL, ENTITY, and LOGICAL_VIEW. The backend validates the format of ResourceId and the validity of upstream resources by resource type. If the creation succeeds, AnalysisSpaceId is returned.
        /// </summary>
        /// <param name="req"><see cref="CreateAnalysisSpaceRequest"/></param>
        /// <returns><see cref="CreateAnalysisSpaceResponse"/></returns>
        public CreateAnalysisSpaceResponse CreateAnalysisSpaceSync(CreateAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<CreateAnalysisSpaceResponse>(req, "CreateAnalysisSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a data catalog.
        /// </summary>
        /// <param name="req"><see cref="CreateCatalogRequest"/></param>
        /// <returns><see cref="CreateCatalogResponse"/></returns>
        public Task<CreateCatalogResponse> CreateCatalog(CreateCatalogRequest req)
        {
            return InternalRequestAsync<CreateCatalogResponse>(req, "CreateCatalog");
        }

        /// <summary>
        /// This API is used to create a data catalog.
        /// </summary>
        /// <param name="req"><see cref="CreateCatalogRequest"/></param>
        /// <returns><see cref="CreateCatalogResponse"/></returns>
        public CreateCatalogResponse CreateCatalogSync(CreateCatalogRequest req)
        {
            return InternalRequestAsync<CreateCatalogResponse>(req, "CreateCatalog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a console user group. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleGroupRequest"/></param>
        /// <returns><see cref="CreateConsoleGroupResponse"/></returns>
        public Task<CreateConsoleGroupResponse> CreateConsoleGroup(CreateConsoleGroupRequest req)
        {
            return InternalRequestAsync<CreateConsoleGroupResponse>(req, "CreateConsoleGroup");
        }

        /// <summary>
        /// This API is used to create a console user group. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleGroupRequest"/></param>
        /// <returns><see cref="CreateConsoleGroupResponse"/></returns>
        public CreateConsoleGroupResponse CreateConsoleGroupSync(CreateConsoleGroupRequest req)
        {
            return InternalRequestAsync<CreateConsoleGroupResponse>(req, "CreateConsoleGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an experiment. An experiment is a container for MLflow training tracking, used to hold training run records and logged models. It supports five types: MACHINE_LEARNING/CLASSIFICATION/REGRESSION/FORECASTING/AGENT. For AutoML types (classification/regression/time-series forecasting), AutoMlConf and TrainingData must also be passed in.
        /// </summary>
        /// <param name="req"><see cref="CreateExperimentRequest"/></param>
        /// <returns><see cref="CreateExperimentResponse"/></returns>
        public Task<CreateExperimentResponse> CreateExperiment(CreateExperimentRequest req)
        {
            return InternalRequestAsync<CreateExperimentResponse>(req, "CreateExperiment");
        }

        /// <summary>
        /// This API is used to create an experiment. An experiment is a container for MLflow training tracking, used to hold training run records and logged models. It supports five types: MACHINE_LEARNING/CLASSIFICATION/REGRESSION/FORECASTING/AGENT. For AutoML types (classification/regression/time-series forecasting), AutoMlConf and TrainingData must also be passed in.
        /// </summary>
        /// <param name="req"><see cref="CreateExperimentRequest"/></param>
        /// <returns><see cref="CreateExperimentResponse"/></returns>
        public CreateExperimentResponse CreateExperimentSync(CreateExperimentRequest req)
        {
            return InternalRequestAsync<CreateExperimentResponse>(req, "CreateExperiment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a file (Notebook, SQL, Python, etc.) in the workspace file tree of Studio (unified development IDE). After successful creation, the complete metadata of the file is returned.
        /// 
        /// **Prerequisites**
        /// 1. The workspace corresponding to `WorkspaceId` exists, and the caller is a member of the workspace;
        /// 2. The parent folder corresponding to `ParentFolderPath` must exist, and the caller must have write permission on it (pass `/` for the root directory);
        /// 3. `FileName` must be unique within the same parent folder (including the file extension);
        /// 4. The extension of `FileName` must match `FileType` (`.ipynb` ↔ `NOTEBOOK_FILE`, `.sql` ↔ `SQL_FILE`);
        /// 5. To create a file with content, pass the content through `Storage` (for large files, use COS transfer; for small files, put the content in `Storage.Content`).
        /// </summary>
        /// <param name="req"><see cref="CreateFileRequest"/></param>
        /// <returns><see cref="CreateFileResponse"/></returns>
        public Task<CreateFileResponse> CreateFile(CreateFileRequest req)
        {
            return InternalRequestAsync<CreateFileResponse>(req, "CreateFile");
        }

        /// <summary>
        /// This API is used to create a file (Notebook, SQL, Python, etc.) in the workspace file tree of Studio (unified development IDE). After successful creation, the complete metadata of the file is returned.
        /// 
        /// **Prerequisites**
        /// 1. The workspace corresponding to `WorkspaceId` exists, and the caller is a member of the workspace;
        /// 2. The parent folder corresponding to `ParentFolderPath` must exist, and the caller must have write permission on it (pass `/` for the root directory);
        /// 3. `FileName` must be unique within the same parent folder (including the file extension);
        /// 4. The extension of `FileName` must match `FileType` (`.ipynb` ↔ `NOTEBOOK_FILE`, `.sql` ↔ `SQL_FILE`);
        /// 5. To create a file with content, pass the content through `Storage` (for large files, use COS transfer; for small files, put the content in `Storage.Content`).
        /// </summary>
        /// <param name="req"><see cref="CreateFileRequest"/></param>
        /// <returns><see cref="CreateFileResponse"/></returns>
        public CreateFileResponse CreateFileSync(CreateFileRequest req)
        {
            return InternalRequestAsync<CreateFileResponse>(req, "CreateFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a folder
        /// </summary>
        /// <param name="req"><see cref="CreateFolderRequest"/></param>
        /// <returns><see cref="CreateFolderResponse"/></returns>
        public Task<CreateFolderResponse> CreateFolder(CreateFolderRequest req)
        {
            return InternalRequestAsync<CreateFolderResponse>(req, "CreateFolder");
        }

        /// <summary>
        /// Create a folder
        /// </summary>
        /// <param name="req"><see cref="CreateFolderRequest"/></param>
        /// <returns><see cref="CreateFolderResponse"/></returns>
        public CreateFolderResponse CreateFolderSync(CreateFolderRequest req)
        {
            return InternalRequestAsync<CreateFolderResponse>(req, "CreateFolder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a storage location.
        /// Use case: This API is used to create a new storage location in a data lake warehouse.
        /// </summary>
        /// <param name="req"><see cref="CreateLocationRequest"/></param>
        /// <returns><see cref="CreateLocationResponse"/></returns>
        public Task<CreateLocationResponse> CreateLocation(CreateLocationRequest req)
        {
            return InternalRequestAsync<CreateLocationResponse>(req, "CreateLocation");
        }

        /// <summary>
        /// This API is used to create a storage location.
        /// Use case: This API is used to create a new storage location in a data lake warehouse.
        /// </summary>
        /// <param name="req"><see cref="CreateLocationRequest"/></param>
        /// <returns><see cref="CreateLocationResponse"/></returns>
        public CreateLocationResponse CreateLocationSync(CreateLocationRequest req)
        {
            return InternalRequestAsync<CreateLocationResponse>(req, "CreateLocation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a model.
        /// </summary>
        /// <param name="req"><see cref="CreateModelRequest"/></param>
        /// <returns><see cref="CreateModelResponse"/></returns>
        public Task<CreateModelResponse> CreateModel(CreateModelRequest req)
        {
            return InternalRequestAsync<CreateModelResponse>(req, "CreateModel");
        }

        /// <summary>
        /// This API is used to create a model.
        /// </summary>
        /// <param name="req"><see cref="CreateModelRequest"/></param>
        /// <returns><see cref="CreateModelResponse"/></returns>
        public CreateModelResponse CreateModelSync(CreateModelRequest req)
        {
            return InternalRequestAsync<CreateModelResponse>(req, "CreateModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a model version.
        /// </summary>
        /// <param name="req"><see cref="CreateModelVersionRequest"/></param>
        /// <returns><see cref="CreateModelVersionResponse"/></returns>
        public Task<CreateModelVersionResponse> CreateModelVersion(CreateModelVersionRequest req)
        {
            return InternalRequestAsync<CreateModelVersionResponse>(req, "CreateModelVersion");
        }

        /// <summary>
        /// This API is used to create a model version.
        /// </summary>
        /// <param name="req"><see cref="CreateModelVersionRequest"/></param>
        /// <returns><see cref="CreateModelVersionResponse"/></returns>
        public CreateModelVersionResponse CreateModelVersionSync(CreateModelVersionRequest req)
        {
            return InternalRequestAsync<CreateModelVersionResponse>(req, "CreateModelVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a SQL script.
        /// </summary>
        /// <param name="req"><see cref="CreateQueryRequest"/></param>
        /// <returns><see cref="CreateQueryResponse"/></returns>
        public Task<CreateQueryResponse> CreateQuery(CreateQueryRequest req)
        {
            return InternalRequestAsync<CreateQueryResponse>(req, "CreateQuery");
        }

        /// <summary>
        /// This API is used to create a SQL script.
        /// </summary>
        /// <param name="req"><see cref="CreateQueryRequest"/></param>
        /// <returns><see cref="CreateQueryResponse"/></returns>
        public CreateQueryResponse CreateQuerySync(CreateQueryRequest req)
        {
            return InternalRequestAsync<CreateQueryResponse>(req, "CreateQuery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a scheduled task.
        /// </summary>
        /// <param name="req"><see cref="CreateScheduledTaskRequest"/></param>
        /// <returns><see cref="CreateScheduledTaskResponse"/></returns>
        public Task<CreateScheduledTaskResponse> CreateScheduledTask(CreateScheduledTaskRequest req)
        {
            return InternalRequestAsync<CreateScheduledTaskResponse>(req, "CreateScheduledTask");
        }

        /// <summary>
        /// This API is used to create a scheduled task.
        /// </summary>
        /// <param name="req"><see cref="CreateScheduledTaskRequest"/></param>
        /// <returns><see cref="CreateScheduledTaskResponse"/></returns>
        public CreateScheduledTaskResponse CreateScheduledTaskSync(CreateScheduledTaskRequest req)
        {
            return InternalRequestAsync<CreateScheduledTaskResponse>(req, "CreateScheduledTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a schema.
        /// </summary>
        /// <param name="req"><see cref="CreateSchemaRequest"/></param>
        /// <returns><see cref="CreateSchemaResponse"/></returns>
        public Task<CreateSchemaResponse> CreateSchema(CreateSchemaRequest req)
        {
            return InternalRequestAsync<CreateSchemaResponse>(req, "CreateSchema");
        }

        /// <summary>
        /// This API is used to create a schema.
        /// </summary>
        /// <param name="req"><see cref="CreateSchemaRequest"/></param>
        /// <returns><see cref="CreateSchemaResponse"/></returns>
        public CreateSchemaResponse CreateSchemaSync(CreateSchemaRequest req)
        {
            return InternalRequestAsync<CreateSchemaResponse>(req, "CreateSchema")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create tags and supports creating tags and their tag values in batches.
        /// </summary>
        /// <param name="req"><see cref="CreateTagsRequest"/></param>
        /// <returns><see cref="CreateTagsResponse"/></returns>
        public Task<CreateTagsResponse> CreateTags(CreateTagsRequest req)
        {
            return InternalRequestAsync<CreateTagsResponse>(req, "CreateTags");
        }

        /// <summary>
        /// This API is used to create tags and supports creating tags and their tag values in batches.
        /// </summary>
        /// <param name="req"><see cref="CreateTagsRequest"/></param>
        /// <returns><see cref="CreateTagsResponse"/></returns>
        public CreateTagsResponse CreateTagsSync(CreateTagsRequest req)
        {
            return InternalRequestAsync<CreateTagsResponse>(req, "CreateTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a volume.
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public Task<CreateVolumeResponse> CreateVolume(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume");
        }

        /// <summary>
        /// This API is used to create a volume.
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public CreateVolumeResponse CreateVolumeSync(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a workflow.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkflowRequest"/></param>
        /// <returns><see cref="CreateWorkflowResponse"/></returns>
        public Task<CreateWorkflowResponse> CreateWorkflow(CreateWorkflowRequest req)
        {
            return InternalRequestAsync<CreateWorkflowResponse>(req, "CreateWorkflow");
        }

        /// <summary>
        /// This API is used to create a workflow.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkflowRequest"/></param>
        /// <returns><see cref="CreateWorkflowResponse"/></returns>
        public CreateWorkflowResponse CreateWorkflowSync(CreateWorkflowRequest req)
        {
            return InternalRequestAsync<CreateWorkflowResponse>(req, "CreateWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a workspace. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspaceRequest"/></param>
        /// <returns><see cref="CreateWorkspaceResponse"/></returns>
        public Task<CreateWorkspaceResponse> CreateWorkspace(CreateWorkspaceRequest req)
        {
            return InternalRequestAsync<CreateWorkspaceResponse>(req, "CreateWorkspace");
        }

        /// <summary>
        /// This API is used to create a workspace. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspaceRequest"/></param>
        /// <returns><see cref="CreateWorkspaceResponse"/></returns>
        public CreateWorkspaceResponse CreateWorkspaceSync(CreateWorkspaceRequest req)
        {
            return InternalRequestAsync<CreateWorkspaceResponse>(req, "CreateWorkspace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Creates a workspace role
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspaceRoleRequest"/></param>
        /// <returns><see cref="CreateWorkspaceRoleResponse"/></returns>
        public Task<CreateWorkspaceRoleResponse> CreateWorkspaceRole(CreateWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<CreateWorkspaceRoleResponse>(req, "CreateWorkspaceRole");
        }

        /// <summary>
        /// Creates a workspace role
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspaceRoleRequest"/></param>
        /// <returns><see cref="CreateWorkspaceRoleResponse"/></returns>
        public CreateWorkspaceRoleResponse CreateWorkspaceRoleSync(CreateWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<CreateWorkspaceRoleResponse>(req, "CreateWorkspaceRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an analysis space (soft delete). AnalysisSpaceId can be obtained through CreateAnalysisSpace, ListAnalysisSpaces, or GetAnalysisSpace.
        /// </summary>
        /// <param name="req"><see cref="DeleteAnalysisSpaceRequest"/></param>
        /// <returns><see cref="DeleteAnalysisSpaceResponse"/></returns>
        public Task<DeleteAnalysisSpaceResponse> DeleteAnalysisSpace(DeleteAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<DeleteAnalysisSpaceResponse>(req, "DeleteAnalysisSpace");
        }

        /// <summary>
        /// This API is used to delete an analysis space (soft delete). AnalysisSpaceId can be obtained through CreateAnalysisSpace, ListAnalysisSpaces, or GetAnalysisSpace.
        /// </summary>
        /// <param name="req"><see cref="DeleteAnalysisSpaceRequest"/></param>
        /// <returns><see cref="DeleteAnalysisSpaceResponse"/></returns>
        public DeleteAnalysisSpaceResponse DeleteAnalysisSpaceSync(DeleteAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<DeleteAnalysisSpaceResponse>(req, "DeleteAnalysisSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a catalog.
        /// </summary>
        /// <param name="req"><see cref="DeleteCatalogRequest"/></param>
        /// <returns><see cref="DeleteCatalogResponse"/></returns>
        public Task<DeleteCatalogResponse> DeleteCatalog(DeleteCatalogRequest req)
        {
            return InternalRequestAsync<DeleteCatalogResponse>(req, "DeleteCatalog");
        }

        /// <summary>
        /// This API is used to delete a catalog.
        /// </summary>
        /// <param name="req"><see cref="DeleteCatalogRequest"/></param>
        /// <returns><see cref="DeleteCatalogResponse"/></returns>
        public DeleteCatalogResponse DeleteCatalogSync(DeleteCatalogRequest req)
        {
            return InternalRequestAsync<DeleteCatalogResponse>(req, "DeleteCatalog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a compute resource.
        /// </summary>
        /// <param name="req"><see cref="DeleteComputeRequest"/></param>
        /// <returns><see cref="DeleteComputeResponse"/></returns>
        public Task<DeleteComputeResponse> DeleteCompute(DeleteComputeRequest req)
        {
            return InternalRequestAsync<DeleteComputeResponse>(req, "DeleteCompute");
        }

        /// <summary>
        /// This API is used to delete a compute resource.
        /// </summary>
        /// <param name="req"><see cref="DeleteComputeRequest"/></param>
        /// <returns><see cref="DeleteComputeResponse"/></returns>
        public DeleteComputeResponse DeleteComputeSync(DeleteComputeRequest req)
        {
            return InternalRequestAsync<DeleteComputeResponse>(req, "DeleteCompute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a console user group. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleGroupsRequest"/></param>
        /// <returns><see cref="DeleteConsoleGroupsResponse"/></returns>
        public Task<DeleteConsoleGroupsResponse> DeleteConsoleGroups(DeleteConsoleGroupsRequest req)
        {
            return InternalRequestAsync<DeleteConsoleGroupsResponse>(req, "DeleteConsoleGroups");
        }

        /// <summary>
        /// This API is used to delete a console user group. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleGroupsRequest"/></param>
        /// <returns><see cref="DeleteConsoleGroupsResponse"/></returns>
        public DeleteConsoleGroupsResponse DeleteConsoleGroupsSync(DeleteConsoleGroupsRequest req)
        {
            return InternalRequestAsync<DeleteConsoleGroupsResponse>(req, "DeleteConsoleGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to move a file to the recycle bin (soft delete) and clear the version records and execution result snapshots of the file.
        /// 
        /// **Prerequisites**
        /// 1. The file corresponding to `FileId` must exist and be in the active state;
        /// 2. The caller must have the delete permission on the file;
        /// 3. The file is not referenced by any workflow task.
        /// 
        /// **Error codes (the Module is `Studio` for all)**
        /// 
        /// | Error Code | InnerCode | Description | Suggestion |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | `WorkspaceId` is missing. | Pass in `WorkspaceId`. |
        /// | `MissingParameter.FileId` | 1030003 | `FileId` is missing. | Pass in `FileId`. |
        /// | `InvalidParameterValue.FileType` | 1030102 | The value of `FileType` is not supported. | Set `FileType` to `FILE`, `NOTEBOOK_FILE`, or `SQL_FILE`. |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | The file does not exist or has been deleted. | Check `FileId`. |
        /// | `ResourceInUse.FileReferencedByTask` | 1030204 | The file is referenced by a workflow task and cannot be deleted. | Remove the reference from the task before deleting the file. |
        /// | `UnauthorizedOperation.FileDeleteDenied` | 1030303 | You do not have the delete permission on the file. | Contact the file owner or workspace administrator for authorization. |
        /// | `InternalError` | 1030900 | An internal service error occurred. | Contact support with the RequestId. |
        /// </summary>
        /// <param name="req"><see cref="DeleteFileRequest"/></param>
        /// <returns><see cref="DeleteFileResponse"/></returns>
        public Task<DeleteFileResponse> DeleteFile(DeleteFileRequest req)
        {
            return InternalRequestAsync<DeleteFileResponse>(req, "DeleteFile");
        }

        /// <summary>
        /// This API is used to move a file to the recycle bin (soft delete) and clear the version records and execution result snapshots of the file.
        /// 
        /// **Prerequisites**
        /// 1. The file corresponding to `FileId` must exist and be in the active state;
        /// 2. The caller must have the delete permission on the file;
        /// 3. The file is not referenced by any workflow task.
        /// 
        /// **Error codes (the Module is `Studio` for all)**
        /// 
        /// | Error Code | InnerCode | Description | Suggestion |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | `WorkspaceId` is missing. | Pass in `WorkspaceId`. |
        /// | `MissingParameter.FileId` | 1030003 | `FileId` is missing. | Pass in `FileId`. |
        /// | `InvalidParameterValue.FileType` | 1030102 | The value of `FileType` is not supported. | Set `FileType` to `FILE`, `NOTEBOOK_FILE`, or `SQL_FILE`. |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | The file does not exist or has been deleted. | Check `FileId`. |
        /// | `ResourceInUse.FileReferencedByTask` | 1030204 | The file is referenced by a workflow task and cannot be deleted. | Remove the reference from the task before deleting the file. |
        /// | `UnauthorizedOperation.FileDeleteDenied` | 1030303 | You do not have the delete permission on the file. | Contact the file owner or workspace administrator for authorization. |
        /// | `InternalError` | 1030900 | An internal service error occurred. | Contact support with the RequestId. |
        /// </summary>
        /// <param name="req"><see cref="DeleteFileRequest"/></param>
        /// <returns><see cref="DeleteFileResponse"/></returns>
        public DeleteFileResponse DeleteFileSync(DeleteFileRequest req)
        {
            return InternalRequestAsync<DeleteFileResponse>(req, "DeleteFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete folder
        /// </summary>
        /// <param name="req"><see cref="DeleteFolderRequest"/></param>
        /// <returns><see cref="DeleteFolderResponse"/></returns>
        public Task<DeleteFolderResponse> DeleteFolder(DeleteFolderRequest req)
        {
            return InternalRequestAsync<DeleteFolderResponse>(req, "DeleteFolder");
        }

        /// <summary>
        /// Delete folder
        /// </summary>
        /// <param name="req"><see cref="DeleteFolderRequest"/></param>
        /// <returns><see cref="DeleteFolderResponse"/></returns>
        public DeleteFolderResponse DeleteFolderSync(DeleteFolderRequest req)
        {
            return InternalRequestAsync<DeleteFolderResponse>(req, "DeleteFolder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a model.
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRequest"/></param>
        /// <returns><see cref="DeleteModelResponse"/></returns>
        public Task<DeleteModelResponse> DeleteModel(DeleteModelRequest req)
        {
            return InternalRequestAsync<DeleteModelResponse>(req, "DeleteModel");
        }

        /// <summary>
        /// This API is used to delete a model.
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRequest"/></param>
        /// <returns><see cref="DeleteModelResponse"/></returns>
        public DeleteModelResponse DeleteModelSync(DeleteModelRequest req)
        {
            return InternalRequestAsync<DeleteModelResponse>(req, "DeleteModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a SQL script.
        /// </summary>
        /// <param name="req"><see cref="DeleteQueryRequest"/></param>
        /// <returns><see cref="DeleteQueryResponse"/></returns>
        public Task<DeleteQueryResponse> DeleteQuery(DeleteQueryRequest req)
        {
            return InternalRequestAsync<DeleteQueryResponse>(req, "DeleteQuery");
        }

        /// <summary>
        /// This API is used to delete a SQL script.
        /// </summary>
        /// <param name="req"><see cref="DeleteQueryRequest"/></param>
        /// <returns><see cref="DeleteQueryResponse"/></returns>
        public DeleteQueryResponse DeleteQuerySync(DeleteQueryRequest req)
        {
            return InternalRequestAsync<DeleteQueryResponse>(req, "DeleteQuery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a scheduled task.
        /// </summary>
        /// <param name="req"><see cref="DeleteScheduledTaskRequest"/></param>
        /// <returns><see cref="DeleteScheduledTaskResponse"/></returns>
        public Task<DeleteScheduledTaskResponse> DeleteScheduledTask(DeleteScheduledTaskRequest req)
        {
            return InternalRequestAsync<DeleteScheduledTaskResponse>(req, "DeleteScheduledTask");
        }

        /// <summary>
        /// This API is used to delete a scheduled task.
        /// </summary>
        /// <param name="req"><see cref="DeleteScheduledTaskRequest"/></param>
        /// <returns><see cref="DeleteScheduledTaskResponse"/></returns>
        public DeleteScheduledTaskResponse DeleteScheduledTaskSync(DeleteScheduledTaskRequest req)
        {
            return InternalRequestAsync<DeleteScheduledTaskResponse>(req, "DeleteScheduledTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a schema.
        /// </summary>
        /// <param name="req"><see cref="DeleteSchemaRequest"/></param>
        /// <returns><see cref="DeleteSchemaResponse"/></returns>
        public Task<DeleteSchemaResponse> DeleteSchema(DeleteSchemaRequest req)
        {
            return InternalRequestAsync<DeleteSchemaResponse>(req, "DeleteSchema");
        }

        /// <summary>
        /// This API is used to delete a schema.
        /// </summary>
        /// <param name="req"><see cref="DeleteSchemaRequest"/></param>
        /// <returns><see cref="DeleteSchemaResponse"/></returns>
        public DeleteSchemaResponse DeleteSchemaSync(DeleteSchemaRequest req)
        {
            return InternalRequestAsync<DeleteSchemaResponse>(req, "DeleteSchema")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a semantic entity (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="DeleteSemanticModelRequest"/></param>
        /// <returns><see cref="DeleteSemanticModelResponse"/></returns>
        public Task<DeleteSemanticModelResponse> DeleteSemanticModel(DeleteSemanticModelRequest req)
        {
            return InternalRequestAsync<DeleteSemanticModelResponse>(req, "DeleteSemanticModel");
        }

        /// <summary>
        /// This API is used to delete a semantic entity (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="DeleteSemanticModelRequest"/></param>
        /// <returns><see cref="DeleteSemanticModelResponse"/></returns>
        public DeleteSemanticModelResponse DeleteSemanticModelSync(DeleteSemanticModelRequest req)
        {
            return InternalRequestAsync<DeleteSemanticModelResponse>(req, "DeleteSemanticModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a table.
        /// </summary>
        /// <param name="req"><see cref="DeleteTableRequest"/></param>
        /// <returns><see cref="DeleteTableResponse"/></returns>
        public Task<DeleteTableResponse> DeleteTable(DeleteTableRequest req)
        {
            return InternalRequestAsync<DeleteTableResponse>(req, "DeleteTable");
        }

        /// <summary>
        /// This API is used to delete a table.
        /// </summary>
        /// <param name="req"><see cref="DeleteTableRequest"/></param>
        /// <returns><see cref="DeleteTableResponse"/></returns>
        public DeleteTableResponse DeleteTableSync(DeleteTableRequest req)
        {
            return InternalRequestAsync<DeleteTableResponse>(req, "DeleteTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete tags in batches. Governance tags are converted to custom tags instead of being physically deleted.
        /// </summary>
        /// <param name="req"><see cref="DeleteTagsRequest"/></param>
        /// <returns><see cref="DeleteTagsResponse"/></returns>
        public Task<DeleteTagsResponse> DeleteTags(DeleteTagsRequest req)
        {
            return InternalRequestAsync<DeleteTagsResponse>(req, "DeleteTags");
        }

        /// <summary>
        /// This API is used to delete tags in batches. Governance tags are converted to custom tags instead of being physically deleted.
        /// </summary>
        /// <param name="req"><see cref="DeleteTagsRequest"/></param>
        /// <returns><see cref="DeleteTagsResponse"/></returns>
        public DeleteTagsResponse DeleteTagsSync(DeleteTagsRequest req)
        {
            return InternalRequestAsync<DeleteTagsResponse>(req, "DeleteTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a view.
        /// </summary>
        /// <param name="req"><see cref="DeleteViewRequest"/></param>
        /// <returns><see cref="DeleteViewResponse"/></returns>
        public Task<DeleteViewResponse> DeleteView(DeleteViewRequest req)
        {
            return InternalRequestAsync<DeleteViewResponse>(req, "DeleteView");
        }

        /// <summary>
        /// This API is used to delete a view.
        /// </summary>
        /// <param name="req"><see cref="DeleteViewRequest"/></param>
        /// <returns><see cref="DeleteViewResponse"/></returns>
        public DeleteViewResponse DeleteViewSync(DeleteViewRequest req)
        {
            return InternalRequestAsync<DeleteViewResponse>(req, "DeleteView")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a data volume.
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public Task<DeleteVolumeResponse> DeleteVolume(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume");
        }

        /// <summary>
        /// This API is used to delete a data volume.
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public DeleteVolumeResponse DeleteVolumeSync(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Deletes a workflow
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkflowRequest"/></param>
        /// <returns><see cref="DeleteWorkflowResponse"/></returns>
        public Task<DeleteWorkflowResponse> DeleteWorkflow(DeleteWorkflowRequest req)
        {
            return InternalRequestAsync<DeleteWorkflowResponse>(req, "DeleteWorkflow");
        }

        /// <summary>
        /// Deletes a workflow
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkflowRequest"/></param>
        /// <returns><see cref="DeleteWorkflowResponse"/></returns>
        public DeleteWorkflowResponse DeleteWorkflowSync(DeleteWorkflowRequest req)
        {
            return InternalRequestAsync<DeleteWorkflowResponse>(req, "DeleteWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete a workspace.
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkspaceRequest"/></param>
        /// <returns><see cref="DeleteWorkspaceResponse"/></returns>
        public Task<DeleteWorkspaceResponse> DeleteWorkspace(DeleteWorkspaceRequest req)
        {
            return InternalRequestAsync<DeleteWorkspaceResponse>(req, "DeleteWorkspace");
        }

        /// <summary>
        /// Delete a workspace.
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkspaceRequest"/></param>
        /// <returns><see cref="DeleteWorkspaceResponse"/></returns>
        public DeleteWorkspaceResponse DeleteWorkspaceSync(DeleteWorkspaceRequest req)
        {
            return InternalRequestAsync<DeleteWorkspaceResponse>(req, "DeleteWorkspace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete a workspace role.
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkspaceRoleRequest"/></param>
        /// <returns><see cref="DeleteWorkspaceRoleResponse"/></returns>
        public Task<DeleteWorkspaceRoleResponse> DeleteWorkspaceRole(DeleteWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<DeleteWorkspaceRoleResponse>(req, "DeleteWorkspaceRole");
        }

        /// <summary>
        /// Delete a workspace role.
        /// </summary>
        /// <param name="req"><see cref="DeleteWorkspaceRoleRequest"/></param>
        /// <returns><see cref="DeleteWorkspaceRoleResponse"/></returns>
        public DeleteWorkspaceRoleResponse DeleteWorkspaceRoleSync(DeleteWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<DeleteWorkspaceRoleResponse>(req, "DeleteWorkspaceRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to take a semantic entity offline (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="DisableSemanticModelRequest"/></param>
        /// <returns><see cref="DisableSemanticModelResponse"/></returns>
        public Task<DisableSemanticModelResponse> DisableSemanticModel(DisableSemanticModelRequest req)
        {
            return InternalRequestAsync<DisableSemanticModelResponse>(req, "DisableSemanticModel");
        }

        /// <summary>
        /// This API is used to take a semantic entity offline (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="DisableSemanticModelRequest"/></param>
        /// <returns><see cref="DisableSemanticModelResponse"/></returns>
        public DisableSemanticModelResponse DisableSemanticModelSync(DisableSemanticModelRequest req)
        {
            return InternalRequestAsync<DisableSemanticModelResponse>(req, "DisableSemanticModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to bring a semantic entity online (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="EnableSemanticModelRequest"/></param>
        /// <returns><see cref="EnableSemanticModelResponse"/></returns>
        public Task<EnableSemanticModelResponse> EnableSemanticModel(EnableSemanticModelRequest req)
        {
            return InternalRequestAsync<EnableSemanticModelResponse>(req, "EnableSemanticModel");
        }

        /// <summary>
        /// This API is used to bring a semantic entity online (in YAML format).
        /// </summary>
        /// <param name="req"><see cref="EnableSemanticModelRequest"/></param>
        /// <returns><see cref="EnableSemanticModelResponse"/></returns>
        public EnableSemanticModelResponse EnableSemanticModelSync(EnableSemanticModelRequest req)
        {
            return InternalRequestAsync<EnableSemanticModelResponse>(req, "EnableSemanticModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to export semantic assets in YAML format.
        /// </summary>
        /// <param name="req"><see cref="ExportSemanticModelRequest"/></param>
        /// <returns><see cref="ExportSemanticModelResponse"/></returns>
        public Task<ExportSemanticModelResponse> ExportSemanticModel(ExportSemanticModelRequest req)
        {
            return InternalRequestAsync<ExportSemanticModelResponse>(req, "ExportSemanticModel");
        }

        /// <summary>
        /// This API is used to export semantic assets in YAML format.
        /// </summary>
        /// <param name="req"><see cref="ExportSemanticModelRequest"/></param>
        /// <returns><see cref="ExportSemanticModelResponse"/></returns>
        public ExportSemanticModelResponse ExportSemanticModelSync(ExportSemanticModelRequest req)
        {
            return InternalRequestAsync<ExportSemanticModelResponse>(req, "ExportSemanticModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the details of an analysis space (basic information only, excluding the resource list). To obtain the resource list, call ListAnalysisSpaceResources.
        /// </summary>
        /// <param name="req"><see cref="GetAnalysisSpaceRequest"/></param>
        /// <returns><see cref="GetAnalysisSpaceResponse"/></returns>
        public Task<GetAnalysisSpaceResponse> GetAnalysisSpace(GetAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<GetAnalysisSpaceResponse>(req, "GetAnalysisSpace");
        }

        /// <summary>
        /// This API is used to obtain the details of an analysis space (basic information only, excluding the resource list). To obtain the resource list, call ListAnalysisSpaceResources.
        /// </summary>
        /// <param name="req"><see cref="GetAnalysisSpaceRequest"/></param>
        /// <returns><see cref="GetAnalysisSpaceResponse"/></returns>
        public GetAnalysisSpaceResponse GetAnalysisSpaceSync(GetAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<GetAnalysisSpaceResponse>(req, "GetAnalysisSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the tag information of assets in batches.
        /// </summary>
        /// <param name="req"><see cref="GetAssetTagsRequest"/></param>
        /// <returns><see cref="GetAssetTagsResponse"/></returns>
        public Task<GetAssetTagsResponse> GetAssetTags(GetAssetTagsRequest req)
        {
            return InternalRequestAsync<GetAssetTagsResponse>(req, "GetAssetTags");
        }

        /// <summary>
        /// This API is used to query the tag information of assets in batches.
        /// </summary>
        /// <param name="req"><see cref="GetAssetTagsRequest"/></param>
        /// <returns><see cref="GetAssetTagsResponse"/></returns>
        public GetAssetTagsResponse GetAssetTagsSync(GetAssetTagsRequest req)
        {
            return InternalRequestAsync<GetAssetTagsResponse>(req, "GetAssetTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query catalog details.
        /// </summary>
        /// <param name="req"><see cref="GetCatalogRequest"/></param>
        /// <returns><see cref="GetCatalogResponse"/></returns>
        public Task<GetCatalogResponse> GetCatalog(GetCatalogRequest req)
        {
            return InternalRequestAsync<GetCatalogResponse>(req, "GetCatalog");
        }

        /// <summary>
        /// This API is used to query catalog details.
        /// </summary>
        /// <param name="req"><see cref="GetCatalogRequest"/></param>
        /// <returns><see cref="GetCatalogResponse"/></returns>
        public GetCatalogResponse GetCatalogSync(GetCatalogRequest req)
        {
            return InternalRequestAsync<GetCatalogResponse>(req, "GetCatalog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain file metadata, optionally including file content, and supports reading historical snapshots by version.
        /// 
        /// **Prerequisites**
        /// 1. Pass in either `FileId` or `FilePath`, at least one is required. If both are passed in, `FileId` takes precedence;
        /// 2. The corresponding file must exist, and the caller must have read permission on the file;
        /// 3. If `VersionId` is passed in, the version must exist.
        /// 
        /// **Error codes (the Module for all is `Studio`)**
        /// 
        /// | Error Code | InnerCode | Description | Troubleshooting Suggestion |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | `WorkspaceId` is missing. | Pass in `WorkspaceId`. |
        /// | `MissingParameter.FileId` | 1030003 | Both `FileId` and `FilePath` are empty. | Pass in either `FileId` or `FilePath`, at least one is required. |
        /// | `InvalidParameterValue.FileType` | 1030102 | The value of `FileType` is not supported. | Set `FileType` to `FILE`, `NOTEBOOK_FILE`, or `SQL_FILE`. |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | The file does not exist or has been deleted. | Check `FileId` or `FilePath`. |
        /// | `ResourceNotFound.FileVersionNotFound` | 1030205 | The specified file version does not exist. | Check `VersionId`, or call `ListFileVersions` to obtain it. |
        /// | `UnauthorizedOperation.FileReadDenied` | 1030304 | You do not have read permission on the file. | Contact the file owner or workspace administrator for authorization. |
        /// | `InternalError` | 1030900 | Internal service error. | Contact support with the `RequestId`. |
        /// </summary>
        /// <param name="req"><see cref="GetFileRequest"/></param>
        /// <returns><see cref="GetFileResponse"/></returns>
        public Task<GetFileResponse> GetFile(GetFileRequest req)
        {
            return InternalRequestAsync<GetFileResponse>(req, "GetFile");
        }

        /// <summary>
        /// This API is used to obtain file metadata, optionally including file content, and supports reading historical snapshots by version.
        /// 
        /// **Prerequisites**
        /// 1. Pass in either `FileId` or `FilePath`, at least one is required. If both are passed in, `FileId` takes precedence;
        /// 2. The corresponding file must exist, and the caller must have read permission on the file;
        /// 3. If `VersionId` is passed in, the version must exist.
        /// 
        /// **Error codes (the Module for all is `Studio`)**
        /// 
        /// | Error Code | InnerCode | Description | Troubleshooting Suggestion |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | `WorkspaceId` is missing. | Pass in `WorkspaceId`. |
        /// | `MissingParameter.FileId` | 1030003 | Both `FileId` and `FilePath` are empty. | Pass in either `FileId` or `FilePath`, at least one is required. |
        /// | `InvalidParameterValue.FileType` | 1030102 | The value of `FileType` is not supported. | Set `FileType` to `FILE`, `NOTEBOOK_FILE`, or `SQL_FILE`. |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | The file does not exist or has been deleted. | Check `FileId` or `FilePath`. |
        /// | `ResourceNotFound.FileVersionNotFound` | 1030205 | The specified file version does not exist. | Check `VersionId`, or call `ListFileVersions` to obtain it. |
        /// | `UnauthorizedOperation.FileReadDenied` | 1030304 | You do not have read permission on the file. | Contact the file owner or workspace administrator for authorization. |
        /// | `InternalError` | 1030900 | Internal service error. | Contact support with the `RequestId`. |
        /// </summary>
        /// <param name="req"><see cref="GetFileRequest"/></param>
        /// <returns><see cref="GetFileResponse"/></returns>
        public GetFileResponse GetFileSync(GetFileRequest req)
        {
            return InternalRequestAsync<GetFileResponse>(req, "GetFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Get folder details.
        /// </summary>
        /// <param name="req"><see cref="GetFolderRequest"/></param>
        /// <returns><see cref="GetFolderResponse"/></returns>
        public Task<GetFolderResponse> GetFolder(GetFolderRequest req)
        {
            return InternalRequestAsync<GetFolderResponse>(req, "GetFolder");
        }

        /// <summary>
        /// Get folder details.
        /// </summary>
        /// <param name="req"><see cref="GetFolderRequest"/></param>
        /// <returns><see cref="GetFolderResponse"/></returns>
        public GetFolderResponse GetFolderSync(GetFolderRequest req)
        {
            return InternalRequestAsync<GetFolderResponse>(req, "GetFolder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain model details.
        /// </summary>
        /// <param name="req"><see cref="GetModelRequest"/></param>
        /// <returns><see cref="GetModelResponse"/></returns>
        public Task<GetModelResponse> GetModel(GetModelRequest req)
        {
            return InternalRequestAsync<GetModelResponse>(req, "GetModel");
        }

        /// <summary>
        /// This API is used to obtain model details.
        /// </summary>
        /// <param name="req"><see cref="GetModelRequest"/></param>
        /// <returns><see cref="GetModelResponse"/></returns>
        public GetModelResponse GetModelSync(GetModelRequest req)
        {
            return InternalRequestAsync<GetModelResponse>(req, "GetModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain model version details.
        /// </summary>
        /// <param name="req"><see cref="GetModelVersionRequest"/></param>
        /// <returns><see cref="GetModelVersionResponse"/></returns>
        public Task<GetModelVersionResponse> GetModelVersion(GetModelVersionRequest req)
        {
            return InternalRequestAsync<GetModelVersionResponse>(req, "GetModelVersion");
        }

        /// <summary>
        /// This API is used to obtain model version details.
        /// </summary>
        /// <param name="req"><see cref="GetModelVersionRequest"/></param>
        /// <returns><see cref="GetModelVersionResponse"/></returns>
        public GetModelVersionResponse GetModelVersionSync(GetModelVersionRequest req)
        {
            return InternalRequestAsync<GetModelVersionResponse>(req, "GetModelVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain SQL script details.
        /// </summary>
        /// <param name="req"><see cref="GetQueryRequest"/></param>
        /// <returns><see cref="GetQueryResponse"/></returns>
        public Task<GetQueryResponse> GetQuery(GetQueryRequest req)
        {
            return InternalRequestAsync<GetQueryResponse>(req, "GetQuery");
        }

        /// <summary>
        /// This API is used to obtain SQL script details.
        /// </summary>
        /// <param name="req"><see cref="GetQueryRequest"/></param>
        /// <returns><see cref="GetQueryResponse"/></returns>
        public GetQueryResponse GetQuerySync(GetQueryRequest req)
        {
            return InternalRequestAsync<GetQueryResponse>(req, "GetQuery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the result of an SQL script execution record.
        /// </summary>
        /// <param name="req"><see cref="GetQueryRunRequest"/></param>
        /// <returns><see cref="GetQueryRunResponse"/></returns>
        public Task<GetQueryRunResponse> GetQueryRun(GetQueryRunRequest req)
        {
            return InternalRequestAsync<GetQueryRunResponse>(req, "GetQueryRun");
        }

        /// <summary>
        /// This API is used to obtain the result of an SQL script execution record.
        /// </summary>
        /// <param name="req"><see cref="GetQueryRunRequest"/></param>
        /// <returns><see cref="GetQueryRunResponse"/></returns>
        public GetQueryRunResponse GetQueryRunSync(GetQueryRunRequest req)
        {
            return InternalRequestAsync<GetQueryRunResponse>(req, "GetQueryRun")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query schema details.
        /// </summary>
        /// <param name="req"><see cref="GetSchemaRequest"/></param>
        /// <returns><see cref="GetSchemaResponse"/></returns>
        public Task<GetSchemaResponse> GetSchema(GetSchemaRequest req)
        {
            return InternalRequestAsync<GetSchemaResponse>(req, "GetSchema");
        }

        /// <summary>
        /// This API is used to query schema details.
        /// </summary>
        /// <param name="req"><see cref="GetSchemaRequest"/></param>
        /// <returns><see cref="GetSchemaResponse"/></returns>
        public GetSchemaResponse GetSchemaSync(GetSchemaRequest req)
        {
            return InternalRequestAsync<GetSchemaResponse>(req, "GetSchema")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a semantic model.
        /// </summary>
        /// <param name="req"><see cref="GetSemanticModelRequest"/></param>
        /// <returns><see cref="GetSemanticModelResponse"/></returns>
        public Task<GetSemanticModelResponse> GetSemanticModel(GetSemanticModelRequest req)
        {
            return InternalRequestAsync<GetSemanticModelResponse>(req, "GetSemanticModel");
        }

        /// <summary>
        /// This API is used to query the details of a semantic model.
        /// </summary>
        /// <param name="req"><see cref="GetSemanticModelRequest"/></param>
        /// <returns><see cref="GetSemanticModelResponse"/></returns>
        public GetSemanticModelResponse GetSemanticModelSync(GetSemanticModelRequest req)
        {
            return InternalRequestAsync<GetSemanticModelResponse>(req, "GetSemanticModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query table details.
        /// </summary>
        /// <param name="req"><see cref="GetTableRequest"/></param>
        /// <returns><see cref="GetTableResponse"/></returns>
        public Task<GetTableResponse> GetTable(GetTableRequest req)
        {
            return InternalRequestAsync<GetTableResponse>(req, "GetTable");
        }

        /// <summary>
        /// This API is used to query table details.
        /// </summary>
        /// <param name="req"><see cref="GetTableRequest"/></param>
        /// <returns><see cref="GetTableResponse"/></returns>
        public GetTableResponse GetTableSync(GetTableRequest req)
        {
            return InternalRequestAsync<GetTableResponse>(req, "GetTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain table metadata in batches. Use case: obtain detailed metadata of tables in batches based on a list of full table names (catalogName.schemaName.tableName). Prerequisites: read permission on the corresponding workspace is required, and only tables in catalogs for which the current workspace has permissions are returned. Permission check: filter tables by obtaining authorized catalog names through getAuthedCatalogNames. Tables that are not within the permission scope are silently skipped. Limitation: FullNames supports a maximum of 20 full table names.
        /// </summary>
        /// <param name="req"><see cref="GetTablesRequest"/></param>
        /// <returns><see cref="GetTablesResponse"/></returns>
        public Task<GetTablesResponse> GetTables(GetTablesRequest req)
        {
            return InternalRequestAsync<GetTablesResponse>(req, "GetTables");
        }

        /// <summary>
        /// This API is used to obtain table metadata in batches. Use case: obtain detailed metadata of tables in batches based on a list of full table names (catalogName.schemaName.tableName). Prerequisites: read permission on the corresponding workspace is required, and only tables in catalogs for which the current workspace has permissions are returned. Permission check: filter tables by obtaining authorized catalog names through getAuthedCatalogNames. Tables that are not within the permission scope are silently skipped. Limitation: FullNames supports a maximum of 20 full table names.
        /// </summary>
        /// <param name="req"><see cref="GetTablesRequest"/></param>
        /// <returns><see cref="GetTablesResponse"/></returns>
        public GetTablesResponse GetTablesSync(GetTablesRequest req)
        {
            return InternalRequestAsync<GetTablesResponse>(req, "GetTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query tag names and tag values in batches by tag ID and value ID. The results correspond to the order of the requested QueryItems.
        /// </summary>
        /// <param name="req"><see cref="GetTagsRequest"/></param>
        /// <returns><see cref="GetTagsResponse"/></returns>
        public Task<GetTagsResponse> GetTags(GetTagsRequest req)
        {
            return InternalRequestAsync<GetTagsResponse>(req, "GetTags");
        }

        /// <summary>
        /// This API is used to query tag names and tag values in batches by tag ID and value ID. The results correspond to the order of the requested QueryItems.
        /// </summary>
        /// <param name="req"><see cref="GetTagsRequest"/></param>
        /// <returns><see cref="GetTagsResponse"/></returns>
        public GetTagsResponse GetTagsSync(GetTagsRequest req)
        {
            return InternalRequestAsync<GetTagsResponse>(req, "GetTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query view details.
        /// </summary>
        /// <param name="req"><see cref="GetViewRequest"/></param>
        /// <returns><see cref="GetViewResponse"/></returns>
        public Task<GetViewResponse> GetView(GetViewRequest req)
        {
            return InternalRequestAsync<GetViewResponse>(req, "GetView");
        }

        /// <summary>
        /// This API is used to query view details.
        /// </summary>
        /// <param name="req"><see cref="GetViewRequest"/></param>
        /// <returns><see cref="GetViewResponse"/></returns>
        public GetViewResponse GetViewSync(GetViewRequest req)
        {
            return InternalRequestAsync<GetViewResponse>(req, "GetView")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get model details.
        /// </summary>
        /// <param name="req"><see cref="GetVolumeRequest"/></param>
        /// <returns><see cref="GetVolumeResponse"/></returns>
        public Task<GetVolumeResponse> GetVolume(GetVolumeRequest req)
        {
            return InternalRequestAsync<GetVolumeResponse>(req, "GetVolume");
        }

        /// <summary>
        /// This API is used to get model details.
        /// </summary>
        /// <param name="req"><see cref="GetVolumeRequest"/></param>
        /// <returns><see cref="GetVolumeResponse"/></returns>
        public GetVolumeResponse GetVolumeSync(GetVolumeRequest req)
        {
            return InternalRequestAsync<GetVolumeResponse>(req, "GetVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query workflow details.
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowRequest"/></param>
        /// <returns><see cref="GetWorkflowResponse"/></returns>
        public Task<GetWorkflowResponse> GetWorkflow(GetWorkflowRequest req)
        {
            return InternalRequestAsync<GetWorkflowResponse>(req, "GetWorkflow");
        }

        /// <summary>
        /// This API is used to query workflow details.
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowRequest"/></param>
        /// <returns><see cref="GetWorkflowResponse"/></returns>
        public GetWorkflowResponse GetWorkflowSync(GetWorkflowRequest req)
        {
            return InternalRequestAsync<GetWorkflowResponse>(req, "GetWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries workflow running details.
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowRunRequest"/></param>
        /// <returns><see cref="GetWorkflowRunResponse"/></returns>
        public Task<GetWorkflowRunResponse> GetWorkflowRun(GetWorkflowRunRequest req)
        {
            return InternalRequestAsync<GetWorkflowRunResponse>(req, "GetWorkflowRun");
        }

        /// <summary>
        /// Queries workflow running details.
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowRunRequest"/></param>
        /// <returns><see cref="GetWorkflowRunResponse"/></returns>
        public GetWorkflowRunResponse GetWorkflowRunSync(GetWorkflowRunRequest req)
        {
            return InternalRequestAsync<GetWorkflowRunResponse>(req, "GetWorkflowRun")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query task execution details
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowTaskRunRequest"/></param>
        /// <returns><see cref="GetWorkflowTaskRunResponse"/></returns>
        public Task<GetWorkflowTaskRunResponse> GetWorkflowTaskRun(GetWorkflowTaskRunRequest req)
        {
            return InternalRequestAsync<GetWorkflowTaskRunResponse>(req, "GetWorkflowTaskRun");
        }

        /// <summary>
        /// Query task execution details
        /// </summary>
        /// <param name="req"><see cref="GetWorkflowTaskRunRequest"/></param>
        /// <returns><see cref="GetWorkflowTaskRunResponse"/></returns>
        public GetWorkflowTaskRunResponse GetWorkflowTaskRunSync(GetWorkflowTaskRunRequest req)
        {
            return InternalRequestAsync<GetWorkflowTaskRunResponse>(req, "GetWorkflowTaskRun")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the details of a workspace.
        /// </summary>
        /// <param name="req"><see cref="GetWorkspaceRequest"/></param>
        /// <returns><see cref="GetWorkspaceResponse"/></returns>
        public Task<GetWorkspaceResponse> GetWorkspace(GetWorkspaceRequest req)
        {
            return InternalRequestAsync<GetWorkspaceResponse>(req, "GetWorkspace");
        }

        /// <summary>
        /// Queries the details of a workspace.
        /// </summary>
        /// <param name="req"><see cref="GetWorkspaceRequest"/></param>
        /// <returns><see cref="GetWorkspaceResponse"/></returns>
        public GetWorkspaceResponse GetWorkspaceSync(GetWorkspaceRequest req)
        {
            return InternalRequestAsync<GetWorkspaceResponse>(req, "GetWorkspace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to grant operation permissions to entities in batches.
        /// </summary>
        /// <param name="req"><see cref="GrantEntityPermissionRequest"/></param>
        /// <returns><see cref="GrantEntityPermissionResponse"/></returns>
        public Task<GrantEntityPermissionResponse> GrantEntityPermission(GrantEntityPermissionRequest req)
        {
            return InternalRequestAsync<GrantEntityPermissionResponse>(req, "GrantEntityPermission");
        }

        /// <summary>
        /// This API is used to grant operation permissions to entities in batches.
        /// </summary>
        /// <param name="req"><see cref="GrantEntityPermissionRequest"/></param>
        /// <returns><see cref="GrantEntityPermissionResponse"/></returns>
        public GrantEntityPermissionResponse GrantEntityPermissionSync(GrantEntityPermissionRequest req)
        {
            return InternalRequestAsync<GrantEntityPermissionResponse>(req, "GrantEntityPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to terminate a workflow run.
        /// </summary>
        /// <param name="req"><see cref="KillWorkflowRunRequest"/></param>
        /// <returns><see cref="KillWorkflowRunResponse"/></returns>
        public Task<KillWorkflowRunResponse> KillWorkflowRun(KillWorkflowRunRequest req)
        {
            return InternalRequestAsync<KillWorkflowRunResponse>(req, "KillWorkflowRun");
        }

        /// <summary>
        /// This API is used to terminate a workflow run.
        /// </summary>
        /// <param name="req"><see cref="KillWorkflowRunRequest"/></param>
        /// <returns><see cref="KillWorkflowRunResponse"/></returns>
        public KillWorkflowRunResponse KillWorkflowRunSync(KillWorkflowRunRequest req)
        {
            return InternalRequestAsync<KillWorkflowRunResponse>(req, "KillWorkflowRun")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of analysis spaces with page-based pagination. Enterprise sharing: visible to all members in the same workspace of the enterprise. The list is sorted by creation time in descending order.
        /// </summary>
        /// <param name="req"><see cref="ListAnalysisSpacesRequest"/></param>
        /// <returns><see cref="ListAnalysisSpacesResponse"/></returns>
        public Task<ListAnalysisSpacesResponse> ListAnalysisSpaces(ListAnalysisSpacesRequest req)
        {
            return InternalRequestAsync<ListAnalysisSpacesResponse>(req, "ListAnalysisSpaces");
        }

        /// <summary>
        /// This API is used to query the list of analysis spaces with page-based pagination. Enterprise sharing: visible to all members in the same workspace of the enterprise. The list is sorted by creation time in descending order.
        /// </summary>
        /// <param name="req"><see cref="ListAnalysisSpacesRequest"/></param>
        /// <returns><see cref="ListAnalysisSpacesResponse"/></returns>
        public ListAnalysisSpacesResponse ListAnalysisSpacesSync(ListAnalysisSpacesRequest req)
        {
            return InternalRequestAsync<ListAnalysisSpacesResponse>(req, "ListAnalysisSpaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the data catalog name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListCatalogNamesRequest"/></param>
        /// <returns><see cref="ListCatalogNamesResponse"/></returns>
        public Task<ListCatalogNamesResponse> ListCatalogNames(ListCatalogNamesRequest req)
        {
            return InternalRequestAsync<ListCatalogNamesResponse>(req, "ListCatalogNames");
        }

        /// <summary>
        /// This API is used to query the data catalog name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListCatalogNamesRequest"/></param>
        /// <returns><see cref="ListCatalogNamesResponse"/></returns>
        public ListCatalogNamesResponse ListCatalogNamesSync(ListCatalogNamesRequest req)
        {
            return InternalRequestAsync<ListCatalogNamesResponse>(req, "ListCatalogNames")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain a paginated list of data catalogs.
        /// </summary>
        /// <param name="req"><see cref="ListCatalogsRequest"/></param>
        /// <returns><see cref="ListCatalogsResponse"/></returns>
        public Task<ListCatalogsResponse> ListCatalogs(ListCatalogsRequest req)
        {
            return InternalRequestAsync<ListCatalogsResponse>(req, "ListCatalogs");
        }

        /// <summary>
        /// This API is used to obtain a paginated list of data catalogs.
        /// </summary>
        /// <param name="req"><see cref="ListCatalogsRequest"/></param>
        /// <returns><see cref="ListCatalogsResponse"/></returns>
        public ListCatalogsResponse ListCatalogsSync(ListCatalogsRequest req)
        {
            return InternalRequestAsync<ListCatalogsResponse>(req, "ListCatalogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the console user group member list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleGroupUsersRequest"/></param>
        /// <returns><see cref="ListConsoleGroupUsersResponse"/></returns>
        public Task<ListConsoleGroupUsersResponse> ListConsoleGroupUsers(ListConsoleGroupUsersRequest req)
        {
            return InternalRequestAsync<ListConsoleGroupUsersResponse>(req, "ListConsoleGroupUsers");
        }

        /// <summary>
        /// Queries the console user group member list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleGroupUsersRequest"/></param>
        /// <returns><see cref="ListConsoleGroupUsersResponse"/></returns>
        public ListConsoleGroupUsersResponse ListConsoleGroupUsersSync(ListConsoleGroupUsersRequest req)
        {
            return InternalRequestAsync<ListConsoleGroupUsersResponse>(req, "ListConsoleGroupUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the console user group list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleGroupsRequest"/></param>
        /// <returns><see cref="ListConsoleGroupsResponse"/></returns>
        public Task<ListConsoleGroupsResponse> ListConsoleGroups(ListConsoleGroupsRequest req)
        {
            return InternalRequestAsync<ListConsoleGroupsResponse>(req, "ListConsoleGroups");
        }

        /// <summary>
        /// Queries the console user group list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleGroupsRequest"/></param>
        /// <returns><see cref="ListConsoleGroupsResponse"/></returns>
        public ListConsoleGroupsResponse ListConsoleGroupsSync(ListConsoleGroupsRequest req)
        {
            return InternalRequestAsync<ListConsoleGroupsResponse>(req, "ListConsoleGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the console role list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleRolesRequest"/></param>
        /// <returns><see cref="ListConsoleRolesResponse"/></returns>
        public Task<ListConsoleRolesResponse> ListConsoleRoles(ListConsoleRolesRequest req)
        {
            return InternalRequestAsync<ListConsoleRolesResponse>(req, "ListConsoleRoles");
        }

        /// <summary>
        /// Queries the console role list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleRolesRequest"/></param>
        /// <returns><see cref="ListConsoleRolesResponse"/></returns>
        public ListConsoleRolesResponse ListConsoleRolesSync(ListConsoleRolesRequest req)
        {
            return InternalRequestAsync<ListConsoleRolesResponse>(req, "ListConsoleRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the console user list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleUsersRequest"/></param>
        /// <returns><see cref="ListConsoleUsersResponse"/></returns>
        public Task<ListConsoleUsersResponse> ListConsoleUsers(ListConsoleUsersRequest req)
        {
            return InternalRequestAsync<ListConsoleUsersResponse>(req, "ListConsoleUsers");
        }

        /// <summary>
        /// Queries the console user list. This API is a console-level API and is only supported in the central region: use ap-guangzhou for the Chinese site and ap-singapore for the international site. Calls from other regions will return UnsupportedRegion.
        /// </summary>
        /// <param name="req"><see cref="ListConsoleUsersRequest"/></param>
        /// <returns><see cref="ListConsoleUsersResponse"/></returns>
        public ListConsoleUsersResponse ListConsoleUsersSync(ListConsoleUsersRequest req)
        {
            return InternalRequestAsync<ListConsoleUsersResponse>(req, "ListConsoleUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query entity permission types.
        /// </summary>
        /// <param name="req"><see cref="ListEntityPermissionScopesRequest"/></param>
        /// <returns><see cref="ListEntityPermissionScopesResponse"/></returns>
        public Task<ListEntityPermissionScopesResponse> ListEntityPermissionScopes(ListEntityPermissionScopesRequest req)
        {
            return InternalRequestAsync<ListEntityPermissionScopesResponse>(req, "ListEntityPermissionScopes");
        }

        /// <summary>
        /// This API is used to query entity permission types.
        /// </summary>
        /// <param name="req"><see cref="ListEntityPermissionScopesRequest"/></param>
        /// <returns><see cref="ListEntityPermissionScopesResponse"/></returns>
        public ListEntityPermissionScopesResponse ListEntityPermissionScopesSync(ListEntityPermissionScopesRequest req)
        {
            return InternalRequestAsync<ListEntityPermissionScopesResponse>(req, "ListEntityPermissionScopes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of authorized entities.
        /// </summary>
        /// <param name="req"><see cref="ListEntityPermissionsRequest"/></param>
        /// <returns><see cref="ListEntityPermissionsResponse"/></returns>
        public Task<ListEntityPermissionsResponse> ListEntityPermissions(ListEntityPermissionsRequest req)
        {
            return InternalRequestAsync<ListEntityPermissionsResponse>(req, "ListEntityPermissions");
        }

        /// <summary>
        /// This API is used to query the list of authorized entities.
        /// </summary>
        /// <param name="req"><see cref="ListEntityPermissionsRequest"/></param>
        /// <returns><see cref="ListEntityPermissionsResponse"/></returns>
        public ListEntityPermissionsResponse ListEntityPermissionsSync(ListEntityPermissionsRequest req)
        {
            return InternalRequestAsync<ListEntityPermissionsResponse>(req, "ListEntityPermissions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query all supported entity types and their display names.
        /// </summary>
        /// <param name="req"><see cref="ListEntityTypeMetasRequest"/></param>
        /// <returns><see cref="ListEntityTypeMetasResponse"/></returns>
        public Task<ListEntityTypeMetasResponse> ListEntityTypeMetas(ListEntityTypeMetasRequest req)
        {
            return InternalRequestAsync<ListEntityTypeMetasResponse>(req, "ListEntityTypeMetas");
        }

        /// <summary>
        /// This API is used to query all supported entity types and their display names.
        /// </summary>
        /// <param name="req"><see cref="ListEntityTypeMetasRequest"/></param>
        /// <returns><see cref="ListEntityTypeMetasResponse"/></returns>
        public ListEntityTypeMetasResponse ListEntityTypeMetasSync(ListEntityTypeMetasRequest req)
        {
            return InternalRequestAsync<ListEntityTypeMetasResponse>(req, "ListEntityTypeMetas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the feature table list.
        /// </summary>
        /// <param name="req"><see cref="ListFeatureTablesRequest"/></param>
        /// <returns><see cref="ListFeatureTablesResponse"/></returns>
        public Task<ListFeatureTablesResponse> ListFeatureTables(ListFeatureTablesRequest req)
        {
            return InternalRequestAsync<ListFeatureTablesResponse>(req, "ListFeatureTables");
        }

        /// <summary>
        /// This API is used to query the feature table list.
        /// </summary>
        /// <param name="req"><see cref="ListFeatureTablesRequest"/></param>
        /// <returns><see cref="ListFeatureTablesResponse"/></returns>
        public ListFeatureTablesResponse ListFeatureTablesSync(ListFeatureTablesRequest req)
        {
            return InternalRequestAsync<ListFeatureTablesResponse>(req, "ListFeatureTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Get the folder and file list
        /// </summary>
        /// <param name="req"><see cref="ListFilesRequest"/></param>
        /// <returns><see cref="ListFilesResponse"/></returns>
        public Task<ListFilesResponse> ListFiles(ListFilesRequest req)
        {
            return InternalRequestAsync<ListFilesResponse>(req, "ListFiles");
        }

        /// <summary>
        /// Get the folder and file list
        /// </summary>
        /// <param name="req"><see cref="ListFilesRequest"/></param>
        /// <returns><see cref="ListFilesResponse"/></returns>
        public ListFilesResponse ListFilesSync(ListFilesRequest req)
        {
            return InternalRequestAsync<ListFilesResponse>(req, "ListFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the storage location list by page.
        /// Use case: This API is used to query the storage location details list in a data lake warehouse by page, with support for pattern matching and snapshot pagination.
        /// </summary>
        /// <param name="req"><see cref="ListLocationsRequest"/></param>
        /// <returns><see cref="ListLocationsResponse"/></returns>
        public Task<ListLocationsResponse> ListLocations(ListLocationsRequest req)
        {
            return InternalRequestAsync<ListLocationsResponse>(req, "ListLocations");
        }

        /// <summary>
        /// This API is used to query the storage location list by page.
        /// Use case: This API is used to query the storage location details list in a data lake warehouse by page, with support for pattern matching and snapshot pagination.
        /// </summary>
        /// <param name="req"><see cref="ListLocationsRequest"/></param>
        /// <returns><see cref="ListLocationsResponse"/></returns>
        public ListLocationsResponse ListLocationsSync(ListLocationsRequest req)
        {
            return InternalRequestAsync<ListLocationsResponse>(req, "ListLocations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain model information by page.
        /// </summary>
        /// <param name="req"><see cref="ListModelsRequest"/></param>
        /// <returns><see cref="ListModelsResponse"/></returns>
        public Task<ListModelsResponse> ListModels(ListModelsRequest req)
        {
            return InternalRequestAsync<ListModelsResponse>(req, "ListModels");
        }

        /// <summary>
        /// This API is used to obtain model information by page.
        /// </summary>
        /// <param name="req"><see cref="ListModelsRequest"/></param>
        /// <returns><see cref="ListModelsResponse"/></returns>
        public ListModelsResponse ListModelsSync(ListModelsRequest req)
        {
            return InternalRequestAsync<ListModelsResponse>(req, "ListModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the SQL script list.
        /// </summary>
        /// <param name="req"><see cref="ListQueriesRequest"/></param>
        /// <returns><see cref="ListQueriesResponse"/></returns>
        public Task<ListQueriesResponse> ListQueries(ListQueriesRequest req)
        {
            return InternalRequestAsync<ListQueriesResponse>(req, "ListQueries");
        }

        /// <summary>
        /// This API is used to obtain the SQL script list.
        /// </summary>
        /// <param name="req"><see cref="ListQueriesRequest"/></param>
        /// <returns><see cref="ListQueriesResponse"/></returns>
        public ListQueriesResponse ListQueriesSync(ListQueriesRequest req)
        {
            return InternalRequestAsync<ListQueriesResponse>(req, "ListQueries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain all running records of a SQL script.
        /// </summary>
        /// <param name="req"><see cref="ListQueryRunsRequest"/></param>
        /// <returns><see cref="ListQueryRunsResponse"/></returns>
        public Task<ListQueryRunsResponse> ListQueryRuns(ListQueryRunsRequest req)
        {
            return InternalRequestAsync<ListQueryRunsResponse>(req, "ListQueryRuns");
        }

        /// <summary>
        /// This API is used to obtain all running records of a SQL script.
        /// </summary>
        /// <param name="req"><see cref="ListQueryRunsRequest"/></param>
        /// <returns><see cref="ListQueryRunsResponse"/></returns>
        public ListQueryRunsResponse ListQueryRunsSync(ListQueryRunsRequest req)
        {
            return InternalRequestAsync<ListQueryRunsResponse>(req, "ListQueryRuns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the list of published SQL scripts.
        /// </summary>
        /// <param name="req"><see cref="ListReleasedQueriesRequest"/></param>
        /// <returns><see cref="ListReleasedQueriesResponse"/></returns>
        public Task<ListReleasedQueriesResponse> ListReleasedQueries(ListReleasedQueriesRequest req)
        {
            return InternalRequestAsync<ListReleasedQueriesResponse>(req, "ListReleasedQueries");
        }

        /// <summary>
        /// This API is used to obtain the list of published SQL scripts.
        /// </summary>
        /// <param name="req"><see cref="ListReleasedQueriesRequest"/></param>
        /// <returns><see cref="ListReleasedQueriesResponse"/></returns>
        public ListReleasedQueriesResponse ListReleasedQueriesSync(ListReleasedQueriesRequest req)
        {
            return InternalRequestAsync<ListReleasedQueriesResponse>(req, "ListReleasedQueries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the execution record list.
        /// </summary>
        /// <param name="req"><see cref="ListScheduledTaskLogsRequest"/></param>
        /// <returns><see cref="ListScheduledTaskLogsResponse"/></returns>
        public Task<ListScheduledTaskLogsResponse> ListScheduledTaskLogs(ListScheduledTaskLogsRequest req)
        {
            return InternalRequestAsync<ListScheduledTaskLogsResponse>(req, "ListScheduledTaskLogs");
        }

        /// <summary>
        /// This API is used to query the execution record list.
        /// </summary>
        /// <param name="req"><see cref="ListScheduledTaskLogsRequest"/></param>
        /// <returns><see cref="ListScheduledTaskLogsResponse"/></returns>
        public ListScheduledTaskLogsResponse ListScheduledTaskLogsSync(ListScheduledTaskLogsRequest req)
        {
            return InternalRequestAsync<ListScheduledTaskLogsResponse>(req, "ListScheduledTaskLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the scheduled task list in a workspace by page. It supports filtering by SessionType, AnalysisSpaceId, and TaskName. The response contains the complete task details, including SkillIds and MCPIds.
        /// </summary>
        /// <param name="req"><see cref="ListScheduledTasksRequest"/></param>
        /// <returns><see cref="ListScheduledTasksResponse"/></returns>
        public Task<ListScheduledTasksResponse> ListScheduledTasks(ListScheduledTasksRequest req)
        {
            return InternalRequestAsync<ListScheduledTasksResponse>(req, "ListScheduledTasks");
        }

        /// <summary>
        /// This API is used to query the scheduled task list in a workspace by page. It supports filtering by SessionType, AnalysisSpaceId, and TaskName. The response contains the complete task details, including SkillIds and MCPIds.
        /// </summary>
        /// <param name="req"><see cref="ListScheduledTasksRequest"/></param>
        /// <returns><see cref="ListScheduledTasksResponse"/></returns>
        public ListScheduledTasksResponse ListScheduledTasksSync(ListScheduledTasksRequest req)
        {
            return InternalRequestAsync<ListScheduledTasksResponse>(req, "ListScheduledTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the database name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListSchemaNamesRequest"/></param>
        /// <returns><see cref="ListSchemaNamesResponse"/></returns>
        public Task<ListSchemaNamesResponse> ListSchemaNames(ListSchemaNamesRequest req)
        {
            return InternalRequestAsync<ListSchemaNamesResponse>(req, "ListSchemaNames");
        }

        /// <summary>
        /// This API is used to query the database name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListSchemaNamesRequest"/></param>
        /// <returns><see cref="ListSchemaNamesResponse"/></returns>
        public ListSchemaNamesResponse ListSchemaNamesSync(ListSchemaNamesRequest req)
        {
            return InternalRequestAsync<ListSchemaNamesResponse>(req, "ListSchemaNames")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the schema list.
        /// </summary>
        /// <param name="req"><see cref="ListSchemasRequest"/></param>
        /// <returns><see cref="ListSchemasResponse"/></returns>
        public Task<ListSchemasResponse> ListSchemas(ListSchemasRequest req)
        {
            return InternalRequestAsync<ListSchemasResponse>(req, "ListSchemas");
        }

        /// <summary>
        /// This API is used to get the schema list.
        /// </summary>
        /// <param name="req"><see cref="ListSchemasRequest"/></param>
        /// <returns><see cref="ListSchemasResponse"/></returns>
        public ListSchemasResponse ListSchemasSync(ListSchemasRequest req)
        {
            return InternalRequestAsync<ListSchemasResponse>(req, "ListSchemas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of semantic models.
        /// </summary>
        /// <param name="req"><see cref="ListSemanticModelsRequest"/></param>
        /// <returns><see cref="ListSemanticModelsResponse"/></returns>
        public Task<ListSemanticModelsResponse> ListSemanticModels(ListSemanticModelsRequest req)
        {
            return InternalRequestAsync<ListSemanticModelsResponse>(req, "ListSemanticModels");
        }

        /// <summary>
        /// This API is used to query the list of semantic models.
        /// </summary>
        /// <param name="req"><see cref="ListSemanticModelsRequest"/></param>
        /// <returns><see cref="ListSemanticModelsResponse"/></returns>
        public ListSemanticModelsResponse ListSemanticModelsSync(ListSemanticModelsRequest req)
        {
            return InternalRequestAsync<ListSemanticModelsResponse>(req, "ListSemanticModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the data table name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListTableNamesRequest"/></param>
        /// <returns><see cref="ListTableNamesResponse"/></returns>
        public Task<ListTableNamesResponse> ListTableNames(ListTableNamesRequest req)
        {
            return InternalRequestAsync<ListTableNamesResponse>(req, "ListTableNames");
        }

        /// <summary>
        /// This API is used to query the data table name list by page.
        /// </summary>
        /// <param name="req"><see cref="ListTableNamesRequest"/></param>
        /// <returns><see cref="ListTableNamesResponse"/></returns>
        public ListTableNamesResponse ListTableNamesSync(ListTableNamesRequest req)
        {
            return InternalRequestAsync<ListTableNamesResponse>(req, "ListTableNames")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the table list.
        /// </summary>
        /// <param name="req"><see cref="ListTablesRequest"/></param>
        /// <returns><see cref="ListTablesResponse"/></returns>
        public Task<ListTablesResponse> ListTables(ListTablesRequest req)
        {
            return InternalRequestAsync<ListTablesResponse>(req, "ListTables");
        }

        /// <summary>
        /// This API is used to get the table list.
        /// </summary>
        /// <param name="req"><see cref="ListTablesRequest"/></param>
        /// <returns><see cref="ListTablesResponse"/></returns>
        public ListTablesResponse ListTablesSync(ListTablesRequest req)
        {
            return InternalRequestAsync<ListTablesResponse>(req, "ListTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the tag list. It supports filtering by conditions and includes pagination.
        /// </summary>
        /// <param name="req"><see cref="ListTagsRequest"/></param>
        /// <returns><see cref="ListTagsResponse"/></returns>
        public Task<ListTagsResponse> ListTags(ListTagsRequest req)
        {
            return InternalRequestAsync<ListTagsResponse>(req, "ListTags");
        }

        /// <summary>
        /// This API is used to query the tag list. It supports filtering by conditions and includes pagination.
        /// </summary>
        /// <param name="req"><see cref="ListTagsRequest"/></param>
        /// <returns><see cref="ListTagsResponse"/></returns>
        public ListTagsResponse ListTagsSync(ListTagsRequest req)
        {
            return InternalRequestAsync<ListTagsResponse>(req, "ListTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of view names with pagination.
        /// </summary>
        /// <param name="req"><see cref="ListViewNamesRequest"/></param>
        /// <returns><see cref="ListViewNamesResponse"/></returns>
        public Task<ListViewNamesResponse> ListViewNames(ListViewNamesRequest req)
        {
            return InternalRequestAsync<ListViewNamesResponse>(req, "ListViewNames");
        }

        /// <summary>
        /// This API is used to query the list of view names with pagination.
        /// </summary>
        /// <param name="req"><see cref="ListViewNamesRequest"/></param>
        /// <returns><see cref="ListViewNamesResponse"/></returns>
        public ListViewNamesResponse ListViewNamesSync(ListViewNamesRequest req)
        {
            return InternalRequestAsync<ListViewNamesResponse>(req, "ListViewNames")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the view list.
        /// </summary>
        /// <param name="req"><see cref="ListViewsRequest"/></param>
        /// <returns><see cref="ListViewsResponse"/></returns>
        public Task<ListViewsResponse> ListViews(ListViewsRequest req)
        {
            return InternalRequestAsync<ListViewsResponse>(req, "ListViews");
        }

        /// <summary>
        /// This API is used to obtain the view list.
        /// </summary>
        /// <param name="req"><see cref="ListViewsRequest"/></param>
        /// <returns><see cref="ListViewsResponse"/></returns>
        public ListViewsResponse ListViewsSync(ListViewsRequest req)
        {
            return InternalRequestAsync<ListViewsResponse>(req, "ListViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain volume information with pagination.
        /// </summary>
        /// <param name="req"><see cref="ListVolumesRequest"/></param>
        /// <returns><see cref="ListVolumesResponse"/></returns>
        public Task<ListVolumesResponse> ListVolumes(ListVolumesRequest req)
        {
            return InternalRequestAsync<ListVolumesResponse>(req, "ListVolumes");
        }

        /// <summary>
        /// This API is used to obtain volume information with pagination.
        /// </summary>
        /// <param name="req"><see cref="ListVolumesRequest"/></param>
        /// <returns><see cref="ListVolumesResponse"/></returns>
        public ListVolumesResponse ListVolumesSync(ListVolumesRequest req)
        {
            return InternalRequestAsync<ListVolumesResponse>(req, "ListVolumes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to list workflow runs.
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowRunsRequest"/></param>
        /// <returns><see cref="ListWorkflowRunsResponse"/></returns>
        public Task<ListWorkflowRunsResponse> ListWorkflowRuns(ListWorkflowRunsRequest req)
        {
            return InternalRequestAsync<ListWorkflowRunsResponse>(req, "ListWorkflowRuns");
        }

        /// <summary>
        /// This API is used to list workflow runs.
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowRunsRequest"/></param>
        /// <returns><see cref="ListWorkflowRunsResponse"/></returns>
        public ListWorkflowRunsResponse ListWorkflowRunsSync(ListWorkflowRunsRequest req)
        {
            return InternalRequestAsync<ListWorkflowRunsResponse>(req, "ListWorkflowRuns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the historical operation list of workflow tasks
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowTaskRunsRequest"/></param>
        /// <returns><see cref="ListWorkflowTaskRunsResponse"/></returns>
        public Task<ListWorkflowTaskRunsResponse> ListWorkflowTaskRuns(ListWorkflowTaskRunsRequest req)
        {
            return InternalRequestAsync<ListWorkflowTaskRunsResponse>(req, "ListWorkflowTaskRuns");
        }

        /// <summary>
        /// Query the historical operation list of workflow tasks
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowTaskRunsRequest"/></param>
        /// <returns><see cref="ListWorkflowTaskRunsResponse"/></returns>
        public ListWorkflowTaskRunsResponse ListWorkflowTaskRunsSync(ListWorkflowTaskRunsRequest req)
        {
            return InternalRequestAsync<ListWorkflowTaskRunsResponse>(req, "ListWorkflowTaskRuns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of workflows.
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowsRequest"/></param>
        /// <returns><see cref="ListWorkflowsResponse"/></returns>
        public Task<ListWorkflowsResponse> ListWorkflows(ListWorkflowsRequest req)
        {
            return InternalRequestAsync<ListWorkflowsResponse>(req, "ListWorkflows");
        }

        /// <summary>
        /// This API is used to query the list of workflows.
        /// </summary>
        /// <param name="req"><see cref="ListWorkflowsRequest"/></param>
        /// <returns><see cref="ListWorkflowsResponse"/></returns>
        public ListWorkflowsResponse ListWorkflowsSync(ListWorkflowsRequest req)
        {
            return InternalRequestAsync<ListWorkflowsResponse>(req, "ListWorkflows")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of users in a workspace user group.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceGroupUsersRequest"/></param>
        /// <returns><see cref="ListWorkspaceGroupUsersResponse"/></returns>
        public Task<ListWorkspaceGroupUsersResponse> ListWorkspaceGroupUsers(ListWorkspaceGroupUsersRequest req)
        {
            return InternalRequestAsync<ListWorkspaceGroupUsersResponse>(req, "ListWorkspaceGroupUsers");
        }

        /// <summary>
        /// This API is used to query the list of users in a workspace user group.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceGroupUsersRequest"/></param>
        /// <returns><see cref="ListWorkspaceGroupUsersResponse"/></returns>
        public ListWorkspaceGroupUsersResponse ListWorkspaceGroupUsersSync(ListWorkspaceGroupUsersRequest req)
        {
            return InternalRequestAsync<ListWorkspaceGroupUsersResponse>(req, "ListWorkspaceGroupUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of user groups in a workspace.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="ListWorkspaceGroupsResponse"/></returns>
        public Task<ListWorkspaceGroupsResponse> ListWorkspaceGroups(ListWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<ListWorkspaceGroupsResponse>(req, "ListWorkspaceGroups");
        }

        /// <summary>
        /// This API is used to query the list of user groups in a workspace.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="ListWorkspaceGroupsResponse"/></returns>
        public ListWorkspaceGroupsResponse ListWorkspaceGroupsSync(ListWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<ListWorkspaceGroupsResponse>(req, "ListWorkspaceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of workspace roles.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceRolesRequest"/></param>
        /// <returns><see cref="ListWorkspaceRolesResponse"/></returns>
        public Task<ListWorkspaceRolesResponse> ListWorkspaceRoles(ListWorkspaceRolesRequest req)
        {
            return InternalRequestAsync<ListWorkspaceRolesResponse>(req, "ListWorkspaceRoles");
        }

        /// <summary>
        /// This API is used to query the list of workspace roles.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceRolesRequest"/></param>
        /// <returns><see cref="ListWorkspaceRolesResponse"/></returns>
        public ListWorkspaceRolesResponse ListWorkspaceRolesSync(ListWorkspaceRolesRequest req)
        {
            return InternalRequestAsync<ListWorkspaceRolesResponse>(req, "ListWorkspaceRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the list of users in a workspace.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceUsersRequest"/></param>
        /// <returns><see cref="ListWorkspaceUsersResponse"/></returns>
        public Task<ListWorkspaceUsersResponse> ListWorkspaceUsers(ListWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<ListWorkspaceUsersResponse>(req, "ListWorkspaceUsers");
        }

        /// <summary>
        /// Queries the list of users in a workspace.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspaceUsersRequest"/></param>
        /// <returns><see cref="ListWorkspaceUsersResponse"/></returns>
        public ListWorkspaceUsersResponse ListWorkspaceUsersSync(ListWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<ListWorkspaceUsersResponse>(req, "ListWorkspaceUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the workspace list. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspacesRequest"/></param>
        /// <returns><see cref="ListWorkspacesResponse"/></returns>
        public Task<ListWorkspacesResponse> ListWorkspaces(ListWorkspacesRequest req)
        {
            return InternalRequestAsync<ListWorkspacesResponse>(req, "ListWorkspaces");
        }

        /// <summary>
        /// This API is used to query the workspace list. This is a console-level API and can only be called in the central region: for the China site, pass in `ap-guangzhou`; for the international site, pass in `ap-singapore`. Calling this API in other regions will return `UnsupportedRegion`.
        /// </summary>
        /// <param name="req"><see cref="ListWorkspacesRequest"/></param>
        /// <returns><see cref="ListWorkspacesResponse"/></returns>
        public ListWorkspacesResponse ListWorkspacesSync(ListWorkspacesRequest req)
        {
            return InternalRequestAsync<ListWorkspacesResponse>(req, "ListWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to publish a SQL script.
        /// </summary>
        /// <param name="req"><see cref="PublishQueryRequest"/></param>
        /// <returns><see cref="PublishQueryResponse"/></returns>
        public Task<PublishQueryResponse> PublishQuery(PublishQueryRequest req)
        {
            return InternalRequestAsync<PublishQueryResponse>(req, "PublishQuery");
        }

        /// <summary>
        /// This API is used to publish a SQL script.
        /// </summary>
        /// <param name="req"><see cref="PublishQueryRequest"/></param>
        /// <returns><see cref="PublishQueryResponse"/></returns>
        public PublishQueryResponse PublishQuerySync(PublishQueryRequest req)
        {
            return InternalRequestAsync<PublishQueryResponse>(req, "PublishQuery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to remove console users in batches (up to 10 at a time; if any precheck fails, the entire request is rejected; during execution, a single failure does not interrupt subsequent deletions, and the final result is determined by SuccessUins/FailItems). This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. Calling it in other regions returns UnsupportedRegion.</p>
        /// </summary>
        /// <param name="req"><see cref="RemoveConsoleUsersRequest"/></param>
        /// <returns><see cref="RemoveConsoleUsersResponse"/></returns>
        public Task<RemoveConsoleUsersResponse> RemoveConsoleUsers(RemoveConsoleUsersRequest req)
        {
            return InternalRequestAsync<RemoveConsoleUsersResponse>(req, "RemoveConsoleUsers");
        }

        /// <summary>
        /// <p>This API is used to remove console users in batches (up to 10 at a time; if any precheck fails, the entire request is rejected; during execution, a single failure does not interrupt subsequent deletions, and the final result is determined by SuccessUins/FailItems). This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. Calling it in other regions returns UnsupportedRegion.</p>
        /// </summary>
        /// <param name="req"><see cref="RemoveConsoleUsersRequest"/></param>
        /// <returns><see cref="RemoveConsoleUsersResponse"/></returns>
        public RemoveConsoleUsersResponse RemoveConsoleUsersSync(RemoveConsoleUsersRequest req)
        {
            return InternalRequestAsync<RemoveConsoleUsersResponse>(req, "RemoveConsoleUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Remove a user group from a workspace.
        /// </summary>
        /// <param name="req"><see cref="RemoveWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="RemoveWorkspaceGroupsResponse"/></returns>
        public Task<RemoveWorkspaceGroupsResponse> RemoveWorkspaceGroups(RemoveWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<RemoveWorkspaceGroupsResponse>(req, "RemoveWorkspaceGroups");
        }

        /// <summary>
        /// Remove a user group from a workspace.
        /// </summary>
        /// <param name="req"><see cref="RemoveWorkspaceGroupsRequest"/></param>
        /// <returns><see cref="RemoveWorkspaceGroupsResponse"/></returns>
        public RemoveWorkspaceGroupsResponse RemoveWorkspaceGroupsSync(RemoveWorkspaceGroupsRequest req)
        {
            return InternalRequestAsync<RemoveWorkspaceGroupsResponse>(req, "RemoveWorkspaceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to remove workspace users in batches (up to 10 at a time). The failure of a single UIN does not affect the removal of other UINs. The success or failure is determined by SuccessUins/FailItems.</p>
        /// </summary>
        /// <param name="req"><see cref="RemoveWorkspaceUsersRequest"/></param>
        /// <returns><see cref="RemoveWorkspaceUsersResponse"/></returns>
        public Task<RemoveWorkspaceUsersResponse> RemoveWorkspaceUsers(RemoveWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<RemoveWorkspaceUsersResponse>(req, "RemoveWorkspaceUsers");
        }

        /// <summary>
        /// <p>This API is used to remove workspace users in batches (up to 10 at a time). The failure of a single UIN does not affect the removal of other UINs. The success or failure is determined by SuccessUins/FailItems.</p>
        /// </summary>
        /// <param name="req"><see cref="RemoveWorkspaceUsersRequest"/></param>
        /// <returns><see cref="RemoveWorkspaceUsersResponse"/></returns>
        public RemoveWorkspaceUsersResponse RemoveWorkspaceUsersSync(RemoveWorkspaceUsersRequest req)
        {
            return InternalRequestAsync<RemoveWorkspaceUsersResponse>(req, "RemoveWorkspaceUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Rerun a workflow
        /// </summary>
        /// <param name="req"><see cref="RerunWorkflowRunRequest"/></param>
        /// <returns><see cref="RerunWorkflowRunResponse"/></returns>
        public Task<RerunWorkflowRunResponse> RerunWorkflowRun(RerunWorkflowRunRequest req)
        {
            return InternalRequestAsync<RerunWorkflowRunResponse>(req, "RerunWorkflowRun");
        }

        /// <summary>
        /// Rerun a workflow
        /// </summary>
        /// <param name="req"><see cref="RerunWorkflowRunRequest"/></param>
        /// <returns><see cref="RerunWorkflowRunResponse"/></returns>
        public RerunWorkflowRunResponse RerunWorkflowRunSync(RerunWorkflowRunRequest req)
        {
            return InternalRequestAsync<RerunWorkflowRunResponse>(req, "RerunWorkflowRun")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to revoke entity operation permissions in batches.
        /// </summary>
        /// <param name="req"><see cref="RevokeEntityPermissionRequest"/></param>
        /// <returns><see cref="RevokeEntityPermissionResponse"/></returns>
        public Task<RevokeEntityPermissionResponse> RevokeEntityPermission(RevokeEntityPermissionRequest req)
        {
            return InternalRequestAsync<RevokeEntityPermissionResponse>(req, "RevokeEntityPermission");
        }

        /// <summary>
        /// This API is used to revoke entity operation permissions in batches.
        /// </summary>
        /// <param name="req"><see cref="RevokeEntityPermissionRequest"/></param>
        /// <returns><see cref="RevokeEntityPermissionResponse"/></returns>
        public RevokeEntityPermissionResponse RevokeEntityPermissionSync(RevokeEntityPermissionRequest req)
        {
            return InternalRequestAsync<RevokeEntityPermissionResponse>(req, "RevokeEntityPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Runs the workflow
        /// </summary>
        /// <param name="req"><see cref="RunWorkflowRequest"/></param>
        /// <returns><see cref="RunWorkflowResponse"/></returns>
        public Task<RunWorkflowResponse> RunWorkflow(RunWorkflowRequest req)
        {
            return InternalRequestAsync<RunWorkflowResponse>(req, "RunWorkflow");
        }

        /// <summary>
        /// Runs the workflow
        /// </summary>
        /// <param name="req"><see cref="RunWorkflowRequest"/></param>
        /// <returns><see cref="RunWorkflowResponse"/></returns>
        public RunWorkflowResponse RunWorkflowSync(RunWorkflowRequest req)
        {
            return InternalRequestAsync<RunWorkflowResponse>(req, "RunWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to perform unified asset search.
        /// </summary>
        /// <param name="req"><see cref="SearchAssetRequest"/></param>
        /// <returns><see cref="SearchAssetResponse"/></returns>
        public Task<SearchAssetResponse> SearchAsset(SearchAssetRequest req)
        {
            return InternalRequestAsync<SearchAssetResponse>(req, "SearchAsset");
        }

        /// <summary>
        /// This API is used to perform unified asset search.
        /// </summary>
        /// <param name="req"><see cref="SearchAssetRequest"/></param>
        /// <returns><see cref="SearchAssetResponse"/></returns>
        public SearchAssetResponse SearchAssetSync(SearchAssetRequest req)
        {
            return InternalRequestAsync<SearchAssetResponse>(req, "SearchAsset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to start a compute resource.
        /// </summary>
        /// <param name="req"><see cref="StartComputeRequest"/></param>
        /// <returns><see cref="StartComputeResponse"/></returns>
        public Task<StartComputeResponse> StartCompute(StartComputeRequest req)
        {
            return InternalRequestAsync<StartComputeResponse>(req, "StartCompute");
        }

        /// <summary>
        /// This API is used to start a compute resource.
        /// </summary>
        /// <param name="req"><see cref="StartComputeRequest"/></param>
        /// <returns><see cref="StartComputeResponse"/></returns>
        public StartComputeResponse StartComputeSync(StartComputeRequest req)
        {
            return InternalRequestAsync<StartComputeResponse>(req, "StartCompute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to stop a compute resource.
        /// </summary>
        /// <param name="req"><see cref="StopComputeRequest"/></param>
        /// <returns><see cref="StopComputeResponse"/></returns>
        public Task<StopComputeResponse> StopCompute(StopComputeRequest req)
        {
            return InternalRequestAsync<StopComputeResponse>(req, "StopCompute");
        }

        /// <summary>
        /// This API is used to stop a compute resource.
        /// </summary>
        /// <param name="req"><see cref="StopComputeRequest"/></param>
        /// <returns><see cref="StopComputeResponse"/></returns>
        public StopComputeResponse StopComputeSync(StopComputeRequest req)
        {
            return InternalRequestAsync<StopComputeResponse>(req, "StopCompute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Unbind workflow Bundle info
        /// Description: This interface is semantically equivalent to Detach in the standard verb list. The name Unbind is retained for compatibility with existing product forms.
        /// </summary>
        /// <param name="req"><see cref="UnbindWorkflowBundleRequest"/></param>
        /// <returns><see cref="UnbindWorkflowBundleResponse"/></returns>
        public Task<UnbindWorkflowBundleResponse> UnbindWorkflowBundle(UnbindWorkflowBundleRequest req)
        {
            return InternalRequestAsync<UnbindWorkflowBundleResponse>(req, "UnbindWorkflowBundle");
        }

        /// <summary>
        /// Unbind workflow Bundle info
        /// Description: This interface is semantically equivalent to Detach in the standard verb list. The name Unbind is retained for compatibility with existing product forms.
        /// </summary>
        /// <param name="req"><see cref="UnbindWorkflowBundleRequest"/></param>
        /// <returns><see cref="UnbindWorkflowBundleResponse"/></returns>
        public UnbindWorkflowBundleResponse UnbindWorkflowBundleSync(UnbindWorkflowBundleRequest req)
        {
            return InternalRequestAsync<UnbindWorkflowBundleResponse>(req, "UnbindWorkflowBundle")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update the basic information of an analysis space, including its name, description, and sample questions. If Name and Description are not passed in, they remain unchanged. ExampleQuestions is a required field and overwrites the existing value. To update resource binding, call UpdateAnalysisSpaceResources.
        /// </summary>
        /// <param name="req"><see cref="UpdateAnalysisSpaceRequest"/></param>
        /// <returns><see cref="UpdateAnalysisSpaceResponse"/></returns>
        public Task<UpdateAnalysisSpaceResponse> UpdateAnalysisSpace(UpdateAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<UpdateAnalysisSpaceResponse>(req, "UpdateAnalysisSpace");
        }

        /// <summary>
        /// This API is used to update the basic information of an analysis space, including its name, description, and sample questions. If Name and Description are not passed in, they remain unchanged. ExampleQuestions is a required field and overwrites the existing value. To update resource binding, call UpdateAnalysisSpaceResources.
        /// </summary>
        /// <param name="req"><see cref="UpdateAnalysisSpaceRequest"/></param>
        /// <returns><see cref="UpdateAnalysisSpaceResponse"/></returns>
        public UpdateAnalysisSpaceResponse UpdateAnalysisSpaceSync(UpdateAnalysisSpaceRequest req)
        {
            return InternalRequestAsync<UpdateAnalysisSpaceResponse>(req, "UpdateAnalysisSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify data catalog information.
        /// Use case: Modify the comment of a data catalog. Pass the `NewComment` field as needed.
        /// Prerequisite: The data catalog must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateCatalogRequest"/></param>
        /// <returns><see cref="UpdateCatalogResponse"/></returns>
        public Task<UpdateCatalogResponse> UpdateCatalog(UpdateCatalogRequest req)
        {
            return InternalRequestAsync<UpdateCatalogResponse>(req, "UpdateCatalog");
        }

        /// <summary>
        /// This API is used to modify data catalog information.
        /// Use case: Modify the comment of a data catalog. Pass the `NewComment` field as needed.
        /// Prerequisite: The data catalog must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateCatalogRequest"/></param>
        /// <returns><see cref="UpdateCatalogResponse"/></returns>
        public UpdateCatalogResponse UpdateCatalogSync(UpdateCatalogRequest req)
        {
            return InternalRequestAsync<UpdateCatalogResponse>(req, "UpdateCatalog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a console user group. This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateConsoleGroupRequest"/></param>
        /// <returns><see cref="UpdateConsoleGroupResponse"/></returns>
        public Task<UpdateConsoleGroupResponse> UpdateConsoleGroup(UpdateConsoleGroupRequest req)
        {
            return InternalRequestAsync<UpdateConsoleGroupResponse>(req, "UpdateConsoleGroup");
        }

        /// <summary>
        /// This API is used to modify a console user group. This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateConsoleGroupRequest"/></param>
        /// <returns><see cref="UpdateConsoleGroupResponse"/></returns>
        public UpdateConsoleGroupResponse UpdateConsoleGroupSync(UpdateConsoleGroupRequest req)
        {
            return InternalRequestAsync<UpdateConsoleGroupResponse>(req, "UpdateConsoleGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a console user role. This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateConsoleUsersRequest"/></param>
        /// <returns><see cref="UpdateConsoleUsersResponse"/></returns>
        public Task<UpdateConsoleUsersResponse> UpdateConsoleUsers(UpdateConsoleUsersRequest req)
        {
            return InternalRequestAsync<UpdateConsoleUsersResponse>(req, "UpdateConsoleUsers");
        }

        /// <summary>
        /// This API is used to modify a console user role. This is a console-level API and can only be called in the central region: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateConsoleUsersRequest"/></param>
        /// <returns><see cref="UpdateConsoleUsersResponse"/></returns>
        public UpdateConsoleUsersResponse UpdateConsoleUsersSync(UpdateConsoleUsersRequest req)
        {
            return InternalRequestAsync<UpdateConsoleUsersResponse>(req, "UpdateConsoleUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update entity operation permissions in batches.
        /// </summary>
        /// <param name="req"><see cref="UpdateEntityPermissionRequest"/></param>
        /// <returns><see cref="UpdateEntityPermissionResponse"/></returns>
        public Task<UpdateEntityPermissionResponse> UpdateEntityPermission(UpdateEntityPermissionRequest req)
        {
            return InternalRequestAsync<UpdateEntityPermissionResponse>(req, "UpdateEntityPermission");
        }

        /// <summary>
        /// This API is used to update entity operation permissions in batches.
        /// </summary>
        /// <param name="req"><see cref="UpdateEntityPermissionRequest"/></param>
        /// <returns><see cref="UpdateEntityPermissionResponse"/></returns>
        public UpdateEntityPermissionResponse UpdateEntityPermissionSync(UpdateEntityPermissionRequest req)
        {
            return InternalRequestAsync<UpdateEntityPermissionResponse>(req, "UpdateEntityPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Update file contents and running configuration (computational resource, default catalog/schema, parameters), and return the file metadata after the update.
        /// 
        /// **Prerequisite**
        /// 1. The file corresponding to FileId must exist and be in active status;
        /// 2. The caller has write permission on the file;
        /// 3. To update only the configuration, do not pass in Storage. To update only the content, do not pass in FileConfig.
        /// 4. If FileConfig.ResourceId is not empty, the match between the resource type and file type will be validated.
        /// 
        /// **Error codes (Module: `Studio`)**
        /// 
        /// | Error Code (Code) | InnerCode | Description | Handling Suggestions |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | lack of WorkspaceId | Please input WorkspaceId |
        /// | `MissingParameter.FileId` | 1030003 | lack of FileId | Please import FileId |
        /// | `InvalidParameterValue.FileType` | 1030102 | FileType value not supported | FileType takes FILE/NOTEBOOK_FILE/SQL_FILE |
        /// | `InvalidParameterValue.ResourceId` | 1030104 | Compute resource type and file type mismatch | Select a computational resource for Python/Notebook and a data analysis resource for SQL |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | File does not exist or has been deleted | confirm the FileId or call GetFile to check the file status |
        /// | `UnauthorizedOperation.FileWriteDenied` | 1030302 | No write permission for this file | Contact the file owner or space admin for authorization |
        /// | `FailedOperation.FileStorageUpdateFailed` | 1030401 | Failed to write file content to storage | Try again later. If the failure persists, contact support with the RequestId. |
        /// | `InternalError` | 1030900 | Internal service error | Please carry the RequestId and contact support |
        /// </summary>
        /// <param name="req"><see cref="UpdateFileRequest"/></param>
        /// <returns><see cref="UpdateFileResponse"/></returns>
        public Task<UpdateFileResponse> UpdateFile(UpdateFileRequest req)
        {
            return InternalRequestAsync<UpdateFileResponse>(req, "UpdateFile");
        }

        /// <summary>
        /// Update file contents and running configuration (computational resource, default catalog/schema, parameters), and return the file metadata after the update.
        /// 
        /// **Prerequisite**
        /// 1. The file corresponding to FileId must exist and be in active status;
        /// 2. The caller has write permission on the file;
        /// 3. To update only the configuration, do not pass in Storage. To update only the content, do not pass in FileConfig.
        /// 4. If FileConfig.ResourceId is not empty, the match between the resource type and file type will be validated.
        /// 
        /// **Error codes (Module: `Studio`)**
        /// 
        /// | Error Code (Code) | InnerCode | Description | Handling Suggestions |
        /// | --- | --- | --- | --- |
        /// | `MissingParameter.WorkspaceId` | 1030001 | lack of WorkspaceId | Please input WorkspaceId |
        /// | `MissingParameter.FileId` | 1030003 | lack of FileId | Please import FileId |
        /// | `InvalidParameterValue.FileType` | 1030102 | FileType value not supported | FileType takes FILE/NOTEBOOK_FILE/SQL_FILE |
        /// | `InvalidParameterValue.ResourceId` | 1030104 | Compute resource type and file type mismatch | Select a computational resource for Python/Notebook and a data analysis resource for SQL |
        /// | `ResourceNotFound.FileNotFound` | 1030203 | File does not exist or has been deleted | confirm the FileId or call GetFile to check the file status |
        /// | `UnauthorizedOperation.FileWriteDenied` | 1030302 | No write permission for this file | Contact the file owner or space admin for authorization |
        /// | `FailedOperation.FileStorageUpdateFailed` | 1030401 | Failed to write file content to storage | Try again later. If the failure persists, contact support with the RequestId. |
        /// | `InternalError` | 1030900 | Internal service error | Please carry the RequestId and contact support |
        /// </summary>
        /// <param name="req"><see cref="UpdateFileRequest"/></param>
        /// <returns><see cref="UpdateFileResponse"/></returns>
        public UpdateFileResponse UpdateFileSync(UpdateFileRequest req)
        {
            return InternalRequestAsync<UpdateFileResponse>(req, "UpdateFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Update folder (supports rename and move)
        /// </summary>
        /// <param name="req"><see cref="UpdateFolderRequest"/></param>
        /// <returns><see cref="UpdateFolderResponse"/></returns>
        public Task<UpdateFolderResponse> UpdateFolder(UpdateFolderRequest req)
        {
            return InternalRequestAsync<UpdateFolderResponse>(req, "UpdateFolder");
        }

        /// <summary>
        /// Update folder (supports rename and move)
        /// </summary>
        /// <param name="req"><see cref="UpdateFolderRequest"/></param>
        /// <returns><see cref="UpdateFolderResponse"/></returns>
        public UpdateFolderResponse UpdateFolderSync(UpdateFolderRequest req)
        {
            return InternalRequestAsync<UpdateFolderResponse>(req, "UpdateFolder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify the storage location
        /// Use case: Modify the name, description, or attribute information of a storage location
        /// Prerequisite: The storage location name must exist
        /// Error code: MetaLakeNotFound - The storage location does not exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateLocationRequest"/></param>
        /// <returns><see cref="UpdateLocationResponse"/></returns>
        public Task<UpdateLocationResponse> UpdateLocation(UpdateLocationRequest req)
        {
            return InternalRequestAsync<UpdateLocationResponse>(req, "UpdateLocation");
        }

        /// <summary>
        /// Modify the storage location
        /// Use case: Modify the name, description, or attribute information of a storage location
        /// Prerequisite: The storage location name must exist
        /// Error code: MetaLakeNotFound - The storage location does not exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateLocationRequest"/></param>
        /// <returns><see cref="UpdateLocationResponse"/></returns>
        public UpdateLocationResponse UpdateLocationSync(UpdateLocationRequest req)
        {
            return InternalRequestAsync<UpdateLocationResponse>(req, "UpdateLocation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify model version information.
        /// Use case: Modify the alias or comment of a model version. Pass the corresponding fields as needed.
        /// Prerequisite: The model version must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateModelVersionRequest"/></param>
        /// <returns><see cref="UpdateModelVersionResponse"/></returns>
        public Task<UpdateModelVersionResponse> UpdateModelVersion(UpdateModelVersionRequest req)
        {
            return InternalRequestAsync<UpdateModelVersionResponse>(req, "UpdateModelVersion");
        }

        /// <summary>
        /// This API is used to modify model version information.
        /// Use case: Modify the alias or comment of a model version. Pass the corresponding fields as needed.
        /// Prerequisite: The model version must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateModelVersionRequest"/></param>
        /// <returns><see cref="UpdateModelVersionResponse"/></returns>
        public UpdateModelVersionResponse UpdateModelVersionSync(UpdateModelVersionRequest req)
        {
            return InternalRequestAsync<UpdateModelVersionResponse>(req, "UpdateModelVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update a SQL script.
        /// </summary>
        /// <param name="req"><see cref="UpdateQueryRequest"/></param>
        /// <returns><see cref="UpdateQueryResponse"/></returns>
        public Task<UpdateQueryResponse> UpdateQuery(UpdateQueryRequest req)
        {
            return InternalRequestAsync<UpdateQueryResponse>(req, "UpdateQuery");
        }

        /// <summary>
        /// This API is used to update a SQL script.
        /// </summary>
        /// <param name="req"><see cref="UpdateQueryRequest"/></param>
        /// <returns><see cref="UpdateQueryResponse"/></returns>
        public UpdateQueryResponse UpdateQuerySync(UpdateQueryRequest req)
        {
            return InternalRequestAsync<UpdateQueryResponse>(req, "UpdateQuery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update a scheduled task (PATCH semantics; only fields that need to be updated are passed in). If SkillIds/ModelId changes, the sandbox Runtime is rebuilt at the next execution. If MCPIds changes, only the prompt soft guidance is refreshed, and the Runtime is not rebuilt. For tri-state fields (SkillIds and MCPIds): if not passed in, the original values are retained; if an empty string is passed in, the values are cleared; if a non-empty value is passed in, the values are overwritten.
        /// </summary>
        /// <param name="req"><see cref="UpdateScheduledTaskRequest"/></param>
        /// <returns><see cref="UpdateScheduledTaskResponse"/></returns>
        public Task<UpdateScheduledTaskResponse> UpdateScheduledTask(UpdateScheduledTaskRequest req)
        {
            return InternalRequestAsync<UpdateScheduledTaskResponse>(req, "UpdateScheduledTask");
        }

        /// <summary>
        /// This API is used to update a scheduled task (PATCH semantics; only fields that need to be updated are passed in). If SkillIds/ModelId changes, the sandbox Runtime is rebuilt at the next execution. If MCPIds changes, only the prompt soft guidance is refreshed, and the Runtime is not rebuilt. For tri-state fields (SkillIds and MCPIds): if not passed in, the original values are retained; if an empty string is passed in, the values are cleared; if a non-empty value is passed in, the values are overwritten.
        /// </summary>
        /// <param name="req"><see cref="UpdateScheduledTaskRequest"/></param>
        /// <returns><see cref="UpdateScheduledTaskResponse"/></returns>
        public UpdateScheduledTaskResponse UpdateScheduledTaskSync(UpdateScheduledTaskRequest req)
        {
            return InternalRequestAsync<UpdateScheduledTaskResponse>(req, "UpdateScheduledTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify schema information.
        /// Use case: This API is used to modify the comment of a schema. Pass in the NewComment field as needed.
        /// Prerequisite: The schema must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateSchemaRequest"/></param>
        /// <returns><see cref="UpdateSchemaResponse"/></returns>
        public Task<UpdateSchemaResponse> UpdateSchema(UpdateSchemaRequest req)
        {
            return InternalRequestAsync<UpdateSchemaResponse>(req, "UpdateSchema");
        }

        /// <summary>
        /// This API is used to modify schema information.
        /// Use case: This API is used to modify the comment of a schema. Pass in the NewComment field as needed.
        /// Prerequisite: The schema must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateSchemaRequest"/></param>
        /// <returns><see cref="UpdateSchemaResponse"/></returns>
        public UpdateSchemaResponse UpdateSchemaSync(UpdateSchemaRequest req)
        {
            return InternalRequestAsync<UpdateSchemaResponse>(req, "UpdateSchema")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify table information.
        /// Use case: Modify the name or comment of a table by passing in the NewName/NewComment fields as needed.
        /// Prerequisite: The table must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateTableRequest"/></param>
        /// <returns><see cref="UpdateTableResponse"/></returns>
        public Task<UpdateTableResponse> UpdateTable(UpdateTableRequest req)
        {
            return InternalRequestAsync<UpdateTableResponse>(req, "UpdateTable");
        }

        /// <summary>
        /// This API is used to modify table information.
        /// Use case: Modify the name or comment of a table by passing in the NewName/NewComment fields as needed.
        /// Prerequisite: The table must exist.
        /// </summary>
        /// <param name="req"><see cref="UpdateTableRequest"/></param>
        /// <returns><see cref="UpdateTableResponse"/></returns>
        public UpdateTableResponse UpdateTableSync(UpdateTableRequest req)
        {
            return InternalRequestAsync<UpdateTableResponse>(req, "UpdateTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the description of a table field.
        /// Use case: Modify the comments of one or more fields in a table.
        /// Prerequisites: The user must have write permission on the target table. The field names must exist in the target table.
        /// </summary>
        /// <param name="req"><see cref="UpdateTableColumnRequest"/></param>
        /// <returns><see cref="UpdateTableColumnResponse"/></returns>
        public Task<UpdateTableColumnResponse> UpdateTableColumn(UpdateTableColumnRequest req)
        {
            return InternalRequestAsync<UpdateTableColumnResponse>(req, "UpdateTableColumn");
        }

        /// <summary>
        /// This API is used to modify the description of a table field.
        /// Use case: Modify the comments of one or more fields in a table.
        /// Prerequisites: The user must have write permission on the target table. The field names must exist in the target table.
        /// </summary>
        /// <param name="req"><see cref="UpdateTableColumnRequest"/></param>
        /// <returns><see cref="UpdateTableColumnResponse"/></returns>
        public UpdateTableColumnResponse UpdateTableColumnSync(UpdateTableColumnRequest req)
        {
            return InternalRequestAsync<UpdateTableColumnResponse>(req, "UpdateTableColumn")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the basic information and values of a tag.
        /// </summary>
        /// <param name="req"><see cref="UpdateTagsRequest"/></param>
        /// <returns><see cref="UpdateTagsResponse"/></returns>
        public Task<UpdateTagsResponse> UpdateTags(UpdateTagsRequest req)
        {
            return InternalRequestAsync<UpdateTagsResponse>(req, "UpdateTags");
        }

        /// <summary>
        /// This API is used to modify the basic information and values of a tag.
        /// </summary>
        /// <param name="req"><see cref="UpdateTagsRequest"/></param>
        /// <returns><see cref="UpdateTagsResponse"/></returns>
        public UpdateTagsResponse UpdateTagsSync(UpdateTagsRequest req)
        {
            return InternalRequestAsync<UpdateTagsResponse>(req, "UpdateTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Updating a Workflow
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkflowRequest"/></param>
        /// <returns><see cref="UpdateWorkflowResponse"/></returns>
        public Task<UpdateWorkflowResponse> UpdateWorkflow(UpdateWorkflowRequest req)
        {
            return InternalRequestAsync<UpdateWorkflowResponse>(req, "UpdateWorkflow");
        }

        /// <summary>
        /// Updating a Workflow
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkflowRequest"/></param>
        /// <returns><see cref="UpdateWorkflowResponse"/></returns>
        public UpdateWorkflowResponse UpdateWorkflowSync(UpdateWorkflowRequest req)
        {
            return InternalRequestAsync<UpdateWorkflowResponse>(req, "UpdateWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a workspace. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceResponse"/></returns>
        public Task<UpdateWorkspaceResponse> UpdateWorkspace(UpdateWorkspaceRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceResponse>(req, "UpdateWorkspace");
        }

        /// <summary>
        /// This API is used to modify a workspace. This is a console-level API and can only be called in central regions: for the China site, pass in ap-guangzhou; for the international site, pass in ap-singapore. If it is called in other regions, UnsupportedRegion will be returned.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceResponse"/></returns>
        public UpdateWorkspaceResponse UpdateWorkspaceSync(UpdateWorkspaceRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceResponse>(req, "UpdateWorkspace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update the role of a user group in a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceGroupsRolesRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceGroupsRolesResponse"/></returns>
        public Task<UpdateWorkspaceGroupsRolesResponse> UpdateWorkspaceGroupsRoles(UpdateWorkspaceGroupsRolesRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceGroupsRolesResponse>(req, "UpdateWorkspaceGroupsRoles");
        }

        /// <summary>
        /// This API is used to update the role of a user group in a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceGroupsRolesRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceGroupsRolesResponse"/></returns>
        public UpdateWorkspaceGroupsRolesResponse UpdateWorkspaceGroupsRolesSync(UpdateWorkspaceGroupsRolesRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceGroupsRolesResponse>(req, "UpdateWorkspaceGroupsRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the user group tag of a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceGroupsTagsRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceGroupsTagsResponse"/></returns>
        public Task<UpdateWorkspaceGroupsTagsResponse> UpdateWorkspaceGroupsTags(UpdateWorkspaceGroupsTagsRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceGroupsTagsResponse>(req, "UpdateWorkspaceGroupsTags");
        }

        /// <summary>
        /// This API is used to modify the user group tag of a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceGroupsTagsRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceGroupsTagsResponse"/></returns>
        public UpdateWorkspaceGroupsTagsResponse UpdateWorkspaceGroupsTagsSync(UpdateWorkspaceGroupsTagsRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceGroupsTagsResponse>(req, "UpdateWorkspaceGroupsTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Updates a workspace role
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceRoleRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceRoleResponse"/></returns>
        public Task<UpdateWorkspaceRoleResponse> UpdateWorkspaceRole(UpdateWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceRoleResponse>(req, "UpdateWorkspaceRole");
        }

        /// <summary>
        /// Updates a workspace role
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceRoleRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceRoleResponse"/></returns>
        public UpdateWorkspaceRoleResponse UpdateWorkspaceRoleSync(UpdateWorkspaceRoleRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceRoleResponse>(req, "UpdateWorkspaceRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the role of a user in a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceUsersRolesRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceUsersRolesResponse"/></returns>
        public Task<UpdateWorkspaceUsersRolesResponse> UpdateWorkspaceUsersRoles(UpdateWorkspaceUsersRolesRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceUsersRolesResponse>(req, "UpdateWorkspaceUsersRoles");
        }

        /// <summary>
        /// This API is used to modify the role of a user in a workspace.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceUsersRolesRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceUsersRolesResponse"/></returns>
        public UpdateWorkspaceUsersRolesResponse UpdateWorkspaceUsersRolesSync(UpdateWorkspaceUsersRolesRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceUsersRolesResponse>(req, "UpdateWorkspaceUsersRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the user tag of a workspace.
        /// This API performs a full overwrite modification: each call replaces all directly bound tags of the specified user with the Tags in the request, rather than appending incrementally.
        /// 1. If Tags (including TagId/TagValueId) are passed in: replace with this batch of tags
        /// 2. If Tags is not passed in or an empty array is passed in ("Tags": []): all directly bound tags of all users in UserUins will be cleared. This operation is irreversible, so call it with caution.
        /// 3. Multiple users will share the same batch of Tags. To modify only a single user, pass only that user in UserUins.
        /// 4. Only tags directly bound to users (Source=1) are cleared. Tags inherited from user groups (Source=2) are not affected.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceUsersTagsRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceUsersTagsResponse"/></returns>
        public Task<UpdateWorkspaceUsersTagsResponse> UpdateWorkspaceUsersTags(UpdateWorkspaceUsersTagsRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceUsersTagsResponse>(req, "UpdateWorkspaceUsersTags");
        }

        /// <summary>
        /// This API is used to modify the user tag of a workspace.
        /// This API performs a full overwrite modification: each call replaces all directly bound tags of the specified user with the Tags in the request, rather than appending incrementally.
        /// 1. If Tags (including TagId/TagValueId) are passed in: replace with this batch of tags
        /// 2. If Tags is not passed in or an empty array is passed in ("Tags": []): all directly bound tags of all users in UserUins will be cleared. This operation is irreversible, so call it with caution.
        /// 3. Multiple users will share the same batch of Tags. To modify only a single user, pass only that user in UserUins.
        /// 4. Only tags directly bound to users (Source=1) are cleared. Tags inherited from user groups (Source=2) are not affected.
        /// </summary>
        /// <param name="req"><see cref="UpdateWorkspaceUsersTagsRequest"/></param>
        /// <returns><see cref="UpdateWorkspaceUsersTagsResponse"/></returns>
        public UpdateWorkspaceUsersTagsResponse UpdateWorkspaceUsersTagsSync(UpdateWorkspaceUsersTagsRequest req)
        {
            return InternalRequestAsync<UpdateWorkspaceUsersTagsResponse>(req, "UpdateWorkspaceUsersTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
