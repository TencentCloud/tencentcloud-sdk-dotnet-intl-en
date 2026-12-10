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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class RecordPlanChannelInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Device ID to which the device channel belongs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// Device name of the device channel
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// Device channel ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// Device channel name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }

        /// <summary>
        /// Affiliated organization name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// Access protocol type of the device to which the channel belongs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessProtocol")]
        public long? AccessProtocol{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "AccessProtocol", this.AccessProtocol);
        }
    }
}

