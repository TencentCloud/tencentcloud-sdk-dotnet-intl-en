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

    public class ListWorkflowsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID, which can be obtained through ListWorkspaces. Required</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Page number, starting from 1. Optional. Default value: 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of items per page. Optional. Default value: 10. Value range: [10, 200]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Keyword for workflow name, used for fuzzy match on WorkflowName. Optional. Single value</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowNameKeyword")]
        public string WorkflowNameKeyword{ get; set; }

        /// <summary>
        /// <p>Workflow name for exact match. Optional. Multiple values are supported, and the relationship between them is OR.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowNames")]
        public string[] WorkflowNames{ get; set; }

        /// <summary>
        /// <p>Workflow ID for exact match. Optional. Multiple values are supported, and the relationship between them is OR.</p><p>For valid values, see <code>Data</code> in the response of <a href="https://www.tencentcloud.com/document/api/1835/138002?from_cn_redirect=1">ListWorkflows</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowIds")]
        public string[] WorkflowIds{ get; set; }

        /// <summary>
        /// <p>UIN of the workflow runner for exact match. Optional. Multiple values are supported, and the relationship between them is OR.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunUserUins")]
        public string[] RunUserUins{ get; set; }

        /// <summary>
        /// <p>Tag name ID for exact match, which can be obtained through tag-related APIs. Optional. Multiple values are supported, and the relationship between them is OR.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelKeyIds")]
        public string[] LabelKeyIds{ get; set; }

        /// <summary>
        /// <p>Tag value ID for exact match, which can be obtained through tag-related APIs. Optional. Multiple values are supported, and the relationship between them is OR.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueIds")]
        public string[] LabelValueIds{ get; set; }

        /// <summary>
        /// <p>Quick filter type. Optional. Single value. Currently, only MY_FAVORITE (my favorites) is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuickSelectionType")]
        public string QuickSelectionType{ get; set; }

        /// <summary>
        /// <p>Sort conditions. The priority of multiple conditions follows the array order. Optional. Allowlist of sortable fields: CreateTime</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBys")]
        public OrderBy[] OrderBys{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "WorkflowNameKeyword", this.WorkflowNameKeyword);
            this.SetParamArraySimple(map, prefix + "WorkflowNames.", this.WorkflowNames);
            this.SetParamArraySimple(map, prefix + "WorkflowIds.", this.WorkflowIds);
            this.SetParamArraySimple(map, prefix + "RunUserUins.", this.RunUserUins);
            this.SetParamArraySimple(map, prefix + "LabelKeyIds.", this.LabelKeyIds);
            this.SetParamArraySimple(map, prefix + "LabelValueIds.", this.LabelValueIds);
            this.SetParamSimple(map, prefix + "QuickSelectionType", this.QuickSelectionType);
            this.SetParamArrayObj(map, prefix + "OrderBys.", this.OrderBys);
        }
    }
}

