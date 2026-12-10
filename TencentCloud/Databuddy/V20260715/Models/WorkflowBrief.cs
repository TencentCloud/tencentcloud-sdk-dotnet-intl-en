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

    public class WorkflowBrief : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workflow name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowName")]
        public string WorkflowName{ get; set; }

        /// <summary>
        /// <p>Workflow ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Creator UIN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>Username of the workflow owner.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUserName")]
        public string OwnerUserName{ get; set; }

        /// <summary>
        /// <p>Workflow owner UIN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUserUin")]
        public string OwnerUserUin{ get; set; }

        /// <summary>
        /// <p>Display name of the workflow owner.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerDisplayName")]
        public string OwnerDisplayName{ get; set; }

        /// <summary>
        /// <p>Creation time, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Tag list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelList")]
        public LabelBrief[] LabelList{ get; set; }

        /// <summary>
        /// <p>Workflow scheduling configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trigger")]
        public WorkflowTriggerConfiguration[] Trigger{ get; set; }

        /// <summary>
        /// <p>Workflow runner UIN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunUserUin")]
        public string RunUserUin{ get; set; }

        /// <summary>
        /// <p>Username of the workflow runner.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunUserName")]
        public string RunUserName{ get; set; }

        /// <summary>
        /// <p>List of workflow task nodes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskList")]
        public WorkflowTaskNodeBrief[] TaskList{ get; set; }

        /// <summary>
        /// <p>List of workflow runs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowRunList")]
        public WorkflowRunBrief[] WorkflowRunList{ get; set; }

        /// <summary>
        /// <p>List of resource group information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupInfoList")]
        public ResourceGroupInfo[] ResourceGroupInfoList{ get; set; }

        /// <summary>
        /// <p>Authorization permission type.<br>PERMISSION_TYPE_UNSPECIFIED: Unspecified permission.<br>MANAGE: Management permission, including all operation permissions.<br>RUN: Run permission, allowing execution of the entity.<br>VIEW: View permission, allowing viewing of the entity content.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permission")]
        public string Permission{ get; set; }

        /// <summary>
        /// <p>Unique identifier of the bundle bound to the workflow. Empty if no bundle is bound.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// <p>Bundle information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleInfo")]
        public string BundleInfo{ get; set; }

        /// <summary>
        /// <p>Git configuration ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitConfigId")]
        public string GitConfigId{ get; set; }

        /// <summary>
        /// <p>Git branch information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitBranch")]
        public string GitBranch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkflowName", this.WorkflowName);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "OwnerUserName", this.OwnerUserName);
            this.SetParamSimple(map, prefix + "OwnerUserUin", this.OwnerUserUin);
            this.SetParamSimple(map, prefix + "OwnerDisplayName", this.OwnerDisplayName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "LabelList.", this.LabelList);
            this.SetParamArrayObj(map, prefix + "Trigger.", this.Trigger);
            this.SetParamSimple(map, prefix + "RunUserUin", this.RunUserUin);
            this.SetParamSimple(map, prefix + "RunUserName", this.RunUserName);
            this.SetParamArrayObj(map, prefix + "TaskList.", this.TaskList);
            this.SetParamArrayObj(map, prefix + "WorkflowRunList.", this.WorkflowRunList);
            this.SetParamArrayObj(map, prefix + "ResourceGroupInfoList.", this.ResourceGroupInfoList);
            this.SetParamSimple(map, prefix + "Permission", this.Permission);
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "BundleInfo", this.BundleInfo);
            this.SetParamSimple(map, prefix + "GitConfigId", this.GitConfigId);
            this.SetParamSimple(map, prefix + "GitBranch", this.GitBranch);
        }
    }
}

