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

    public class WorkflowRun : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Main account ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>Workflow name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowName")]
        public string WorkflowName{ get; set; }

        /// <summary>
        /// <p>Workflow ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>Workflow run ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowRunId")]
        public string WorkflowRunId{ get; set; }

        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Trigger mode. Valid values: Scheduler, ManualTrigger, and Event (see SchedulerTriggerType).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public string TriggerType{ get; set; }

        /// <summary>
        /// <p>Run start time, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunStartTime")]
        public string RunStartTime{ get; set; }

        /// <summary>
        /// <p>Start time of the pending state, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PendingStartTime")]
        public string PendingStartTime{ get; set; }

        /// <summary>
        /// <p>Start time of the queue state, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueStartTime")]
        public string QueueStartTime{ get; set; }

        /// <summary>
        /// <p>Run end time, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunEndTime")]
        public string RunEndTime{ get; set; }

        /// <summary>
        /// <p>Time when the run enters the final state, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Run duration, in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunCostTime")]
        public string RunCostTime{ get; set; }

        /// <summary>
        /// <p>Time spent in concurrent queue, in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueCostTime")]
        public string QueueCostTime{ get; set; }

        /// <summary>
        /// <p>Time spent waiting for resources, in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PendingCostTime")]
        public string PendingCostTime{ get; set; }

        /// <summary>
        /// <p>Run status. Valid values: CREATE (&quot;Initializing&quot;), QUEUED (&quot;Queued&quot;), PENDING (&quot;Pending&quot;), RUNNING (&quot;Running&quot;), SKIPPED (&quot;Skipped&quot;), SUCCESS (&quot;Succeeded&quot;), FAILED (&quot;Failed&quot;), TERMINATING (&quot;Terminating&quot;), TERMINATED (&quot;Terminated&quot;), and CANCELLED (&quot;Manually canceled&quot;).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunState")]
        public string RunState{ get; set; }

        /// <summary>
        /// <p>Compute resources (set of resource group IDs for the task).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupIds")]
        public string[] ResourceGroupIds{ get; set; }

        /// <summary>
        /// <p>UIN of the user who runs the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunUserUin")]
        public string RunUserUin{ get; set; }

        /// <summary>
        /// <p>Name of the user who runs the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunUserName")]
        public string RunUserName{ get; set; }

        /// <summary>
        /// <p>Error code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCodeString")]
        public string ErrorCodeString{ get; set; }

        /// <summary>
        /// <p>Run parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowParams")]
        public string WorkflowParams{ get; set; }

        /// <summary>
        /// <p>Workflow version ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowVersionId")]
        public string WorkflowVersionId{ get; set; }

        /// <summary>
        /// <p>Indicates whether the current workflow supports rerun.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportRerun")]
        public bool? SupportRerun{ get; set; }

        /// <summary>
        /// <p>Creation time of the workflow run, in milliseconds timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Number of reruns.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RerunTimes")]
        public long? RerunTimes{ get; set; }

        /// <summary>
        /// <p>Task scope of the run, which is a list of task IDs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedTaskIds")]
        public string[] SelectedTaskIds{ get; set; }

        /// <summary>
        /// <p>List of resource group information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupInfoList")]
        public ResourceGroupInfo[] ResourceGroupInfoList{ get; set; }

        /// <summary>
        /// <p>Tag list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelList")]
        public LabelBrief[] LabelList{ get; set; }

        /// <summary>
        /// <p>Parent workflow run ID. This parameter is unique to runs triggered by nested workflows.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentWorkflowRunId")]
        public string ParentWorkflowRunId{ get; set; }

        /// <summary>
        /// <p>Parent workflow task run ID. This parameter is unique to runs triggered by nested workflows.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentWorkflowTaskRunId")]
        public string ParentWorkflowTaskRunId{ get; set; }

        /// <summary>
        /// <p>Parent workflow task run name. This parameter is unique to runs triggered by nested workflows.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentWorkflowTaskRunName")]
        public string ParentWorkflowTaskRunName{ get; set; }

        /// <summary>
        /// <p>Authorization permission type.<br>PERMISSION_TYPE_UNSPECIFIED: Unspecified permission.<br>MANAGE: Management permission, which includes all operation permissions.<br>RUN: Run permission, which allows executing entities.<br>VIEW: View permission, which allows viewing entity content.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permission")]
        public string Permission{ get; set; }

        /// <summary>
        /// <p>Parameters entered by the user during advanced workflow runtime.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedParameters")]
        public AdvancedParameter[] AdvancedParameters{ get; set; }

        /// <summary>
        /// <p>Scheduled time.</p><p>Parameter format: Millisecond timestamp (UTC).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduledTime")]
        public string ScheduledTime{ get; set; }

        /// <summary>
        /// <p>Configuration of the file arrival method for workflow scheduling.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileArrivalConfig")]
        public FileArrivalConfig FileArrivalConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "WorkflowName", this.WorkflowName);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamSimple(map, prefix + "WorkflowRunId", this.WorkflowRunId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamSimple(map, prefix + "RunStartTime", this.RunStartTime);
            this.SetParamSimple(map, prefix + "PendingStartTime", this.PendingStartTime);
            this.SetParamSimple(map, prefix + "QueueStartTime", this.QueueStartTime);
            this.SetParamSimple(map, prefix + "RunEndTime", this.RunEndTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "RunCostTime", this.RunCostTime);
            this.SetParamSimple(map, prefix + "QueueCostTime", this.QueueCostTime);
            this.SetParamSimple(map, prefix + "PendingCostTime", this.PendingCostTime);
            this.SetParamSimple(map, prefix + "RunState", this.RunState);
            this.SetParamArraySimple(map, prefix + "ResourceGroupIds.", this.ResourceGroupIds);
            this.SetParamSimple(map, prefix + "RunUserUin", this.RunUserUin);
            this.SetParamSimple(map, prefix + "RunUserName", this.RunUserName);
            this.SetParamSimple(map, prefix + "ErrorCodeString", this.ErrorCodeString);
            this.SetParamSimple(map, prefix + "WorkflowParams", this.WorkflowParams);
            this.SetParamSimple(map, prefix + "WorkflowVersionId", this.WorkflowVersionId);
            this.SetParamSimple(map, prefix + "SupportRerun", this.SupportRerun);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RerunTimes", this.RerunTimes);
            this.SetParamArraySimple(map, prefix + "SelectedTaskIds.", this.SelectedTaskIds);
            this.SetParamArrayObj(map, prefix + "ResourceGroupInfoList.", this.ResourceGroupInfoList);
            this.SetParamArrayObj(map, prefix + "LabelList.", this.LabelList);
            this.SetParamSimple(map, prefix + "ParentWorkflowRunId", this.ParentWorkflowRunId);
            this.SetParamSimple(map, prefix + "ParentWorkflowTaskRunId", this.ParentWorkflowTaskRunId);
            this.SetParamSimple(map, prefix + "ParentWorkflowTaskRunName", this.ParentWorkflowTaskRunName);
            this.SetParamSimple(map, prefix + "Permission", this.Permission);
            this.SetParamArrayObj(map, prefix + "AdvancedParameters.", this.AdvancedParameters);
            this.SetParamSimple(map, prefix + "ScheduledTime", this.ScheduledTime);
            this.SetParamObj(map, prefix + "FileArrivalConfig.", this.FileArrivalConfig);
        }
    }
}

