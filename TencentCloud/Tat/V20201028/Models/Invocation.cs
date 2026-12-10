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

namespace TencentCloud.Tat.V20201028.Models
{
    using System.Collections.Generic;

    public class Invocation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Execution activity ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationId")]
        public string InvocationId{ get; set; }

        /// <summary>
        /// Command ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandId")]
        public string CommandId{ get; set; }

        /// <summary>
        /// Name of the executed command.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandName")]
        public string CommandName{ get; set; }

        /// <summary>
        /// Execution task status. valid values:.
        /// 
        /// - PENDING: waiting for distribution.
        /// - RUNNING: command is running.
        /// - CANCELLING: canceling.
        /// - SUCCESS: command success.
        /// - TIMEOUT: command timeout.
        /// - FAILED: command FAILED.
        /// - CANCELLED: all commands canceled.
        /// - PARTIAL_FAILED: the command partially failed.
        /// - PARTIAL_CANCELLED: the command is partially canceled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationStatus")]
        public string InvocationStatus{ get; set; }

        /// <summary>
        /// Execution task information list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationTaskBasicInfoSet")]
        public InvocationTaskBasicInfo[] InvocationTaskBasicInfoSet{ get; set; }

        /// <summary>
        /// Execution activity description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Execute the activity start time. the format is YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// Execute activity end time. format: YYYY-MM-DDThh:MM:ssZ.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Execution activity createtime. format: YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// Update time of the execution activity. the format is YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// Values of custom parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public string Parameters{ get; set; }

        /// <summary>
        /// Default custom parameter value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultParameters")]
        public string DefaultParameters{ get; set; }

        /// <summary>
        /// Type of the instance executing the command. Valid values: `CVM`, `LIGHTHOUSE`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceKind")]
        public string InstanceKind{ get; set; }

        /// <summary>
        /// The user who executes the command on the instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Invocation source.
        /// 
        /// - USER: originate from user invocation.
        /// - INVOKER: originate from scheduled execution.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationSource")]
        public string InvocationSource{ get; set; }

        /// <summary>
        /// Base64-encoded command
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandContent")]
        public string CommandContent{ get; set; }

        /// <summary>
        /// Command type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandType")]
        public string CommandType{ get; set; }

        /// <summary>
        /// Command timeout period, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// Working directory for executing the command.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkingDirectory")]
        public string WorkingDirectory{ get; set; }

        /// <summary>
        /// The COS bucket URL for uploading logs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputCOSBucketUrl")]
        public string OutputCOSBucketUrl{ get; set; }

        /// <summary>
        /// The COS bucket directory where the logs are saved.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputCOSKeyPrefix")]
        public string OutputCOSKeyPrefix{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InvocationId", this.InvocationId);
            this.SetParamSimple(map, prefix + "CommandId", this.CommandId);
            this.SetParamSimple(map, prefix + "CommandName", this.CommandName);
            this.SetParamSimple(map, prefix + "InvocationStatus", this.InvocationStatus);
            this.SetParamArrayObj(map, prefix + "InvocationTaskBasicInfoSet.", this.InvocationTaskBasicInfoSet);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamSimple(map, prefix + "Parameters", this.Parameters);
            this.SetParamSimple(map, prefix + "DefaultParameters", this.DefaultParameters);
            this.SetParamSimple(map, prefix + "InstanceKind", this.InstanceKind);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "InvocationSource", this.InvocationSource);
            this.SetParamSimple(map, prefix + "CommandContent", this.CommandContent);
            this.SetParamSimple(map, prefix + "CommandType", this.CommandType);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "WorkingDirectory", this.WorkingDirectory);
            this.SetParamSimple(map, prefix + "OutputCOSBucketUrl", this.OutputCOSBucketUrl);
            this.SetParamSimple(map, prefix + "OutputCOSKeyPrefix", this.OutputCOSKeyPrefix);
        }
    }
}

