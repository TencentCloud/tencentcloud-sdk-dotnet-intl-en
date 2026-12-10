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

namespace TencentCloud.Ims.V20201229.Models
{
    using System.Collections.Generic;

    public class ObjectResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// This field is used to return the recognized object scenario result, such as QR code, logo, and image OCR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scene")]
        public string Scene{ get; set; }

        /// <summary>
        /// This field is used to return the operation suggestion for the current maliciousness tag. When you get the determination result, the returned value indicates the operation suggested by the system. We recommend you handle different types of violations and suggestions according to your business needs. <br>Returned values: **Block**, **Review**, **Pass**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// This field is used to return the maliciousness tag in the detection result, which represents the moderation result suggested by the model. We recommend you handle different types of violations and suggestions according to your business needs. <br>Returned values: **Normal**: normal; **Porn**: pornographic; **Abuse**: abusive; **Ad**: advertising; **Custom**: custom type of non-compliant content and other offensive, unsafe, or inappropriate types of content.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// This field is used to return the detection result for a subtag under the current maliciousness tag, such as *Porn-SexBehavior*.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubLabel")]
        public string SubLabel{ get; set; }

        /// <summary>
        /// This field is used to return the hit score of a subtag under the current maliciousness tag. Value range: **0–100**; for example, *Porn-SexBehavior 99* indicates that the hit score of the *Porn-SexBehavior* tag for the recognized content is 99.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public ulong? Score{ get; set; }

        /// <summary>
        /// This field is used to return the name of the recognized object.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Names")]
        public string[] Names{ get; set; }

        /// <summary>
        /// This field is used to return the details of the recognized object, such as number, hit tag name, and position coordinates. For more information on the returned value, see the description of the [ObjectDetail](https://intl.cloud.tencent.com/document/api/1125/53274?from_cn_redirect=1#ObjectDetail) data structure.
        ///  
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Details")]
        public ObjectDetail[] Details{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Scene", this.Scene);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "SubLabel", this.SubLabel);
            this.SetParamSimple(map, prefix + "Score", this.Score);
            this.SetParamArraySimple(map, prefix + "Names.", this.Names);
            this.SetParamArrayObj(map, prefix + "Details.", this.Details);
        }
    }
}

