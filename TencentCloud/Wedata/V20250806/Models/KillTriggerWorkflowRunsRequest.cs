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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class KillTriggerWorkflowRunsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Project ID.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Workflow ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// Specifies the workflow execution ID to be stopped.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowExecutionIdList")]
        public string[] WorkflowExecutionIdList{ get; set; }

        /// <summary>
        /// When specifying an empty workflow run, whether all terminate running workflow execution.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("All")]
        public bool? All{ get; set; }

        /// <summary>
        /// Whether to stop only waiting workflow runs when specifying empty workflow runs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pending")]
        public bool? Pending{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamArraySimple(map, prefix + "WorkflowExecutionIdList.", this.WorkflowExecutionIdList);
            this.SetParamSimple(map, prefix + "All", this.All);
            this.SetParamSimple(map, prefix + "Pending", this.Pending);
        }
    }
}

