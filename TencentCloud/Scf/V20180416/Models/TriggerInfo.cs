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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class TriggerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether to enable
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// Function version or alias
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qualifier")]
        public string Qualifier{ get; set; }

        /// <summary>
        /// Trigger name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerName")]
        public string TriggerName{ get; set; }

        /// <summary>
        /// Trigger type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Detailed configuration of trigger
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerDesc")]
        public string TriggerDesc{ get; set; }

        /// <summary>
        /// Whether the trigger is available
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableStatus")]
        public string AvailableStatus{ get; set; }

        /// <summary>
        /// Custom parameter
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomArgument")]
        public string CustomArgument{ get; set; }

        /// <summary>
        /// Trigger creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddTime")]
        public string AddTime{ get; set; }

        /// <summary>
        /// Trigger last modified time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModTime")]
        public string ModTime{ get; set; }

        /// <summary>
        /// Minimum resource ID of trigger
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        [System.Obsolete]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Trigger-Function binding status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindStatus")]
        [System.Obsolete]
        public string BindStatus{ get; set; }

        /// <summary>
        /// Trigger type. Two-way means that the trigger can be manipulated in both consoles, while one-way means that the trigger can be created only in the SCF Console
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerAttribute")]
        [System.Obsolete]
        public string TriggerAttribute{ get; set; }

        /// <summary>
        /// Description of a custom trigger 
        /// Note: This parameter may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "Qualifier", this.Qualifier);
            this.SetParamSimple(map, prefix + "TriggerName", this.TriggerName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TriggerDesc", this.TriggerDesc);
            this.SetParamSimple(map, prefix + "AvailableStatus", this.AvailableStatus);
            this.SetParamSimple(map, prefix + "CustomArgument", this.CustomArgument);
            this.SetParamSimple(map, prefix + "AddTime", this.AddTime);
            this.SetParamSimple(map, prefix + "ModTime", this.ModTime);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "BindStatus", this.BindStatus);
            this.SetParamSimple(map, prefix + "TriggerAttribute", this.TriggerAttribute);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

