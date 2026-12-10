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

    public class ListWorkflowRunsRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Current page
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// Page size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// Total number of records
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// Total pages
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPageNumber")]
        public long? TotalPageNumber{ get; set; }

        /// <summary>
        /// Workflow run list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public WorkflowRun[] Items{ get; set; }

        /// <summary>
        /// Workflow run status statistics.
        /// The statistics are based on all data under the current filter conditions, regardless of PageNumber/PageSize.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizStateEnumInfos")]
        public ScheduleBizEnumBrief[] BizStateEnumInfos{ get; set; }

        /// <summary>
        /// Workflow run error code statistics.
        /// The statistics are based on all data under the current filter conditions, regardless of PageNumber/PageSize.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizErrorCodeEnumInfos")]
        public ScheduleBizEnumBrief[] BizErrorCodeEnumInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "TotalPageNumber", this.TotalPageNumber);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamArrayObj(map, prefix + "BizStateEnumInfos.", this.BizStateEnumInfos);
            this.SetParamArrayObj(map, prefix + "BizErrorCodeEnumInfos.", this.BizErrorCodeEnumInfos);
        }
    }
}

