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

    public class UpdateWorkflowRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID, which can be obtained through ListWorkspaces. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>ID of the workflow to update, which can be obtained through ListWorkflows. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>List of field names to clear, used to reset the specified fields to empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldToRemoveList")]
        public string[] FieldToRemoveList{ get; set; }

        /// <summary>
        /// <p>Updated workflow configuration. Only the parts that need to be changed are required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSetting")]
        public Workflow NewSetting{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamArraySimple(map, prefix + "FieldToRemoveList.", this.FieldToRemoveList);
            this.SetParamObj(map, prefix + "NewSetting.", this.NewSetting);
        }
    }
}

