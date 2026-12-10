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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ModifyRemoteWriteTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// Log topic id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Task status.
        /// 0: disabled, 1: enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// RemoteWrite task name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Valid values: 1: private network; 2: public network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public ulong? NetType{ get; set; }

        /// <summary>
        /// VPC id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// Target service name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public string Target{ get; set; }

        /// <summary>
        /// Destination address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteWriteURL")]
        public string RemoteWriteURL{ get; set; }

        /// <summary>
        /// Valid values: 0: no authentication; 1: basic_auth; 2: token.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public ulong? AuthType{ get; set; }

        /// <summary>
        /// Authentication information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthInfo")]
        public RemoteWriteAuthInfo AuthInfo{ get; set; }

        /// <summary>
        /// Backend service type
        /// -1 No
        /// 0 CVM
        /// 1025 CLB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualGatewayType")]
        public long? VirtualGatewayType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "NetType", this.NetType);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Target", this.Target);
            this.SetParamSimple(map, prefix + "RemoteWriteURL", this.RemoteWriteURL);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamObj(map, prefix + "AuthInfo.", this.AuthInfo);
            this.SetParamSimple(map, prefix + "VirtualGatewayType", this.VirtualGatewayType);
        }
    }
}

