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

namespace TencentCloud.Redis.V20180412.Models
{
    using System.Collections.Generic;

    public class ModifyInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance modification operation. Valid values:
        /// - rename: rename an instance.
        /// - modifyProject: modify the project to which the instance belongs.
        /// - modifyAutoRenew: modify the instance renewal flag.
        /// - modifyDeleteProtectionSwitch: modify the instance deletion protection switch status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// Instance ID. Log in to the [Redis console](https://console.tencentcloud.com/redis/instance) and copy it in the instance list. The maximum number of instances per request is 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// New name of the instance. Only Chinese characters, letters, digits, underscores (_), and delimiters (-) are supported. The length can be up to 60 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNames")]
        public string[] InstanceNames{ get; set; }

        /// <summary>
        /// Project ID. Log in to the [Project Management](https://console.tencentcloud.com/project) page of the Redis console and copy the project ID in **Project Name**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// Auto-renewal flag.
        /// 
        /// - 0: default status (manual renewal).
        /// - 1: automatic renewal.
        /// - 2: no automatic renewal.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenews")]
        public long?[] AutoRenews{ get; set; }

        /// <summary>
        /// Deletion protection switch. - 0: disabled by default; - 1: enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteProtectionSwitches")]
        public long?[] DeleteProtectionSwitches{ get; set; }

        /// <summary>
        /// This parameter is currently being deprecated and can still be used by existing users. It is recommended that new users use InstanceIds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        [System.Obsolete]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Disused
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        [System.Obsolete]
        public string InstanceName{ get; set; }

        /// <summary>
        /// This parameter has been deprecated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenew")]
        [System.Obsolete]
        public long? AutoRenew{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "InstanceNames.", this.InstanceNames);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamArraySimple(map, prefix + "AutoRenews.", this.AutoRenews);
            this.SetParamArraySimple(map, prefix + "DeleteProtectionSwitches.", this.DeleteProtectionSwitches);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AutoRenew", this.AutoRenew);
        }
    }
}

