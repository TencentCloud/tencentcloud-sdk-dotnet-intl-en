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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class DescribeNodeBatchRunRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Application ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>Index Number</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long? Index{ get; set; }

        /// <summary>
        /// <p>Workflow Node ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public string NodeId{ get; set; }

        /// <summary>
        /// <p>Associated node of the sub-workflow</p><p>node_id_a.node_id_b[1]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubWorkflowNodePath")]
        public string SubWorkflowNodePath{ get; set; }

        /// <summary>
        /// <p>Workflow running ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowRunId")]
        public string WorkflowRunId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
            this.SetParamSimple(map, prefix + "SubWorkflowNodePath", this.SubWorkflowNodePath);
            this.SetParamSimple(map, prefix + "WorkflowRunId", this.WorkflowRunId);
        }
    }
}

