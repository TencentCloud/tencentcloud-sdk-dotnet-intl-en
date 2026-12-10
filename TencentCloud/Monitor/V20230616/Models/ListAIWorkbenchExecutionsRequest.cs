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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class ListAIWorkbenchExecutionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of items per page</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerPage")]
        public long? PerPage{ get; set; }

        /// <summary>
        /// <p>Page number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNo")]
        public long? PageNo{ get; set; }

        /// <summary>
        /// <p>Filter by Agent</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// <p>Filter by status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Execution ID list filter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionIds")]
        public string[] ExecutionIds{ get; set; }

        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIds")]
        public string[] TaskIds{ get; set; }

        /// <summary>
        /// <p>Trigger mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public string TriggerType{ get; set; }

        /// <summary>
        /// <p>Key value</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>Whether to enable</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PerPage", this.PerPage);
            this.SetParamSimple(map, prefix + "PageNo", this.PageNo);
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "ExecutionIds.", this.ExecutionIds);
            this.SetParamArraySimple(map, prefix + "TaskIds.", this.TaskIds);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

