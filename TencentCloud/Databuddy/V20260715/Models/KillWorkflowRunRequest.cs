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

    public class KillWorkflowRunRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID, which can be obtained through ListWorkspaces. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Workflow ID, which can be obtained through ListWorkflows. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>List of workflow run IDs to terminate, which can be obtained through ListWorkflowRuns.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowRunIds")]
        public string[] WorkflowRunIds{ get; set; }

        /// <summary>
        /// <p>Indicates whether to terminate all runs of the workflow that have not entered a final state. Optional. Default value: false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KillAllRuns")]
        public bool? KillAllRuns{ get; set; }

        /// <summary>
        /// <p>Indicates whether to terminate only runs in the Pending state. Optional. Default value: false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyKillPendingRuns")]
        public bool? OnlyKillPendingRuns{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamArraySimple(map, prefix + "WorkflowRunIds.", this.WorkflowRunIds);
            this.SetParamSimple(map, prefix + "KillAllRuns", this.KillAllRuns);
            this.SetParamSimple(map, prefix + "OnlyKillPendingRuns", this.OnlyKillPendingRuns);
        }
    }
}

