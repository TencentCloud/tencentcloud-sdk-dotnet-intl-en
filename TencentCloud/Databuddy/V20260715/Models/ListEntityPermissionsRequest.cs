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

    public class ListEntityPermissionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Entity ID, the unique identifier of the target resource, corresponding to EntityType. It can be obtained through the list API of the corresponding resource type. For example, workflows can be obtained through ListWorkflows, files/folders through ListFiles, data connections through ListConnections, dashboards through ListDashboards, compute resources through ListComputes, and offline ingestion tasks through ListBatchIngestionTasks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public string EntityId{ get; set; }

        /// <summary>
        /// <p>Entity type. Valid values can be queried through the ListEntityTypeMetas API (which returns all entity types supported by the current workspace). Common values include WORKFLOW (workflow), FOLDER (folder), FILE (file), and DASHBOARD (dashboard).</p><p>If a type outside the valid values is passed in, the API returns an empty list instead of an error.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityType")]
        public string EntityType{ get; set; }

        /// <summary>
        /// <p>Page number. Default value: 1. Values less than 1 are treated as 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of items per page. Default value: 10. The value range is [10,200]. Values outside this range are automatically adjusted to the nearest boundary.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
            this.SetParamSimple(map, prefix + "EntityType", this.EntityType);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}

