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

    public class ListWorkspacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Exact match by workspace ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Fuzzy match by workspace name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceKeyword")]
        public string WorkspaceKeyword{ get; set; }

        /// <summary>
        /// <p>Filter by workspace status (multiple selection): 0=Unspecified 1=Creating 2=Failed to create 3=Running normally 4=Deleted</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusList")]
        public long?[] StatusList{ get; set; }

        /// <summary>
        /// <p>Sort by multiple fields, for example, [{Name: 'CreateTime', Direction: 'Desc'}]. If a single field is passed in, sorting is performed by that field. By default, sorting is performed by creation time in descending order.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBys")]
        public OrderBy[] OrderBys{ get; set; }

        /// <summary>
        /// <p>Page number, starting from 1. Default value: 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of items per page. Default value: 10. Minimum value: 10. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Filter by workspace region (multiple selection), for example, ap-guangzhou.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceRegion")]
        public string[] WorkspaceRegion{ get; set; }

        /// <summary>
        /// <p>Filter by creator UIN (multiple selection).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string[] Creator{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkspaceKeyword", this.WorkspaceKeyword);
            this.SetParamArraySimple(map, prefix + "StatusList.", this.StatusList);
            this.SetParamArrayObj(map, prefix + "OrderBys.", this.OrderBys);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArraySimple(map, prefix + "WorkspaceRegion.", this.WorkspaceRegion);
            this.SetParamArraySimple(map, prefix + "Creator.", this.Creator);
        }
    }
}

