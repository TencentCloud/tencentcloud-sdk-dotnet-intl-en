/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class SemanticModelVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Identifier
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// Metadata status. 3-Draft, 1-Published, 2-Offline.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataStatus")]
        public long? MetadataStatus{ get; set; }

        /// <summary>
        /// Person in Charge ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerId")]
        public string OwnerId{ get; set; }

        /// <summary>
        /// Owner.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerName")]
        public string OwnerName{ get; set; }

        /// <summary>
        /// List of associated metric IDs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedMetricIdList")]
        public string[] RelatedMetricIdList{ get; set; }

        /// <summary>
        /// List of associated metrics.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedMetricList")]
        public SimpleMetricVO[] RelatedMetricList{ get; set; }

        /// <summary>
        /// Primary node.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainNode")]
        public SourceVO MainNode{ get; set; }

        /// <summary>
        /// Node tree.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeTree")]
        public NodeTreeVO NodeTree{ get; set; }

        /// <summary>
        /// Publisher ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishUserId")]
        public string PublishUserId{ get; set; }

        /// <summary>
        /// Publisher.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishUserName")]
        public string PublishUserName{ get; set; }

        /// <summary>
        /// Publish time (a millisecond timestamp).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTime")]
        public string PublishTime{ get; set; }

        /// <summary>
        /// Application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TenantId")]
        public string TenantId{ get; set; }

        /// <summary>
        /// Root account ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUserId")]
        public string OwnerUserId{ get; set; }

        /// <summary>
        /// Sub-account ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// Unique ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueId")]
        public string UniqueId{ get; set; }

        /// <summary>
        /// Read/write permission. Valid values: 0 (read-only) and 1 (read/write).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionStatus")]
        public long? PermissionStatus{ get; set; }

        /// <summary>
        /// Table list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableList")]
        public SourceVO[] TableList{ get; set; }

        /// <summary>
        /// YAML ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YamlId")]
        public string YamlId{ get; set; }

        /// <summary>
        /// Creation source type. Valid values: 0 (form creation) and 1 (YAML creation).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSourceType")]
        public long? CreateSourceType{ get; set; }

        /// <summary>
        /// Creator ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserId")]
        public string CreateUserId{ get; set; }

        /// <summary>
        /// Creator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserName")]
        public string CreateUserName{ get; set; }

        /// <summary>
        /// Creation time (a millisecond timestamp).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Updater ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserId")]
        public string UpdateUserId{ get; set; }

        /// <summary>
        /// Updater
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserName")]
        public string UpdateUserName{ get; set; }

        /// <summary>
        /// Update time (a millisecond timestamp).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Workspace ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// Workspace name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceName")]
        public string WorkspaceName{ get; set; }

        /// <summary>
        /// Directory ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// Directory name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// Permission list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionPoints")]
        public long?[] PermissionPoints{ get; set; }

        /// <summary>
        /// Associated dimension list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedDimensionList")]
        public SimpleDimensionVO[] RelatedDimensionList{ get; set; }

        /// <summary>
        /// Tag list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagRefVO[] Tags{ get; set; }

        /// <summary>
        /// Logical view list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewList")]
        public SimpleLogicalViewVO[] LogicalViewList{ get; set; }

        /// <summary>
        /// <p>Directory source: TCC / SETATS. It is an empty string in direct connection scenarios.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// Main table data source type: the data source type of the main table when the main table is directly connected (such as MYSQL / DORIS); the data source type of the main logical view when the main table is a logical view; an empty string for platform access (METALAKE / SETATS) or when there is no main table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceType")]
        public string DatasourceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "MetadataStatus", this.MetadataStatus);
            this.SetParamSimple(map, prefix + "OwnerId", this.OwnerId);
            this.SetParamSimple(map, prefix + "OwnerName", this.OwnerName);
            this.SetParamArraySimple(map, prefix + "RelatedMetricIdList.", this.RelatedMetricIdList);
            this.SetParamArrayObj(map, prefix + "RelatedMetricList.", this.RelatedMetricList);
            this.SetParamObj(map, prefix + "MainNode.", this.MainNode);
            this.SetParamObj(map, prefix + "NodeTree.", this.NodeTree);
            this.SetParamSimple(map, prefix + "PublishUserId", this.PublishUserId);
            this.SetParamSimple(map, prefix + "PublishUserName", this.PublishUserName);
            this.SetParamSimple(map, prefix + "PublishTime", this.PublishTime);
            this.SetParamSimple(map, prefix + "TenantId", this.TenantId);
            this.SetParamSimple(map, prefix + "OwnerUserId", this.OwnerUserId);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "UniqueId", this.UniqueId);
            this.SetParamSimple(map, prefix + "PermissionStatus", this.PermissionStatus);
            this.SetParamArrayObj(map, prefix + "TableList.", this.TableList);
            this.SetParamSimple(map, prefix + "YamlId", this.YamlId);
            this.SetParamSimple(map, prefix + "CreateSourceType", this.CreateSourceType);
            this.SetParamSimple(map, prefix + "CreateUserId", this.CreateUserId);
            this.SetParamSimple(map, prefix + "CreateUserName", this.CreateUserName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateUserId", this.UpdateUserId);
            this.SetParamSimple(map, prefix + "UpdateUserName", this.UpdateUserName);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkspaceName", this.WorkspaceName);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamArraySimple(map, prefix + "PermissionPoints.", this.PermissionPoints);
            this.SetParamArrayObj(map, prefix + "RelatedDimensionList.", this.RelatedDimensionList);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "LogicalViewList.", this.LogicalViewList);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "DatasourceType", this.DatasourceType);
        }
    }
}

