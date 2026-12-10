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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class ModifyInstanceKeyValConfigsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// File name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// Add configuration list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddItems")]
        public InstanceConfigItem[] AddItems{ get; set; }

        /// <summary>
        /// Update configuration list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateItems")]
        public InstanceConfigItem[] UpdateItems{ get; set; }

        /// <summary>
        /// Delete configuration list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelItems")]
        public InstanceConfigItem[] DelItems{ get; set; }

        /// <summary>
        /// Remarks (within 50 words)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Hot update list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HotUpdateItems")]
        public InstanceConfigItem[] HotUpdateItems{ get; set; }

        /// <summary>
        /// Delete configuration list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteItems")]
        public InstanceConfigItem DeleteItems{ get; set; }

        /// <summary>
        /// IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPAddress")]
        public string IPAddress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamArrayObj(map, prefix + "AddItems.", this.AddItems);
            this.SetParamArrayObj(map, prefix + "UpdateItems.", this.UpdateItems);
            this.SetParamArrayObj(map, prefix + "DelItems.", this.DelItems);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamArrayObj(map, prefix + "HotUpdateItems.", this.HotUpdateItems);
            this.SetParamObj(map, prefix + "DeleteItems.", this.DeleteItems);
            this.SetParamSimple(map, prefix + "IPAddress", this.IPAddress);
        }
    }
}

