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

    public class ListAnalysisSpacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID, which can be obtained from the current DataBuddy workspace context.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Filter by analysis space type. Valid values: 1 (regular space, default) and 2 (temporary analysis space). null or 0 is treated as 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceType")]
        public long? SpaceType{ get; set; }

        /// <summary>
        /// <p>Page number, starting from 1. If not specified, the default value is 1. If explicitly specified, the value must be greater than or equal to 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Number of items per page. If not specified, the default value is 10. If explicitly specified, the value must be between 10 and 200.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Name keyword.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>List of analysis space IDs, which can be obtained through the ListAnalysisSpaces API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceIds")]
        public string[] AnalysisSpaceIds{ get; set; }

        /// <summary>
        /// <p>Start update time, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartUpdateTime")]
        public long? StartUpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "SpaceType", this.SpaceType);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamArraySimple(map, prefix + "AnalysisSpaceIds.", this.AnalysisSpaceIds);
            this.SetParamSimple(map, prefix + "StartUpdateTime", this.StartUpdateTime);
        }
    }
}

