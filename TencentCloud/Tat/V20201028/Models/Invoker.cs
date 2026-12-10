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

    public class Invoker : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Invoker ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokerId")]
        public string InvokerId{ get; set; }

        /// <summary>
        /// Invoker name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Executor type. currently only support SCHEDULE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Command ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandId")]
        public string CommandId{ get; set; }

        /// <summary>
        /// Username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Custom parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public string Parameters{ get; set; }

        /// <summary>
        /// Instance ID list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// Whether to enable the invoker.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// Executor periodic schedule. recurring invoker will return this field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleSettings")]
        public ScheduleSettings ScheduleSettings{ get; set; }

        /// <summary>
        /// Creation time. the format is YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// Last modified. the format is YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InvokerId", this.InvokerId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "CommandId", this.CommandId);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Parameters", this.Parameters);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamObj(map, prefix + "ScheduleSettings.", this.ScheduleSettings);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
        }
    }
}

