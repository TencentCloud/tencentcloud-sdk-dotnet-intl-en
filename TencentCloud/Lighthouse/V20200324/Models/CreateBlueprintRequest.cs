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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class CreateBlueprintRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Image name, which can contain up to 60 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlueprintName")]
        public string BlueprintName{ get; set; }

        /// <summary>
        /// Image description, which can contain up to 60 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// ID of the instance for which to make an image.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Whether to forcibly shut down the instance before creating the image 
        /// Valid values: 
        /// `True`: Shut down and instance first 
        /// `False`: Create the image when the instance is running 
        /// Default: `True` 
        /// Note that if you create an image when the instance is running, there might be data loss.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForcePowerOff")]
        public bool? ForcePowerOff{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BlueprintName", this.BlueprintName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ForcePowerOff", this.ForcePowerOff);
        }
    }
}

