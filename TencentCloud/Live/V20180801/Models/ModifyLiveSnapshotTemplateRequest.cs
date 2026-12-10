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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class ModifyLiveSnapshotTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Template ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// The COS application ID.
        /// **Please note that this parameter is required now**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosAppId")]
        public long? CosAppId{ get; set; }

        /// <summary>
        /// The COS bucket name.
        /// Note: Do not include the `-[appid]` part in the value of `CosBucket`.
        /// **Please note that this parameter is required now**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucket")]
        public string CosBucket{ get; set; }

        /// <summary>
        /// The COS region.
        /// **Please note that this parameter is required now**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosRegion")]
        public string CosRegion{ get; set; }

        /// <summary>
        /// Template name.
        /// Maximum length: 255 bytes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// Description.
        /// Maximum length: 1,024 bytes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Screencapturing interval in seconds. Default value: 10s.
        /// Value range: 5-300s.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotInterval")]
        public long? SnapshotInterval{ get; set; }

        /// <summary>
        /// Screenshot width. Default value: 0 (original width).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// Screenshot height. Default value: 0 (original height).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// Whether to enable porn detection. Default value: 0.
        /// 0: do not enable.
        /// 1: enable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PornFlag")]
        public long? PornFlag{ get; set; }

        /// <summary>
        /// COS bucket folder prefix.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPrefix")]
        public string CosPrefix{ get; set; }

        /// <summary>
        /// COS filename.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosFileName")]
        public string CosFileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "CosAppId", this.CosAppId);
            this.SetParamSimple(map, prefix + "CosBucket", this.CosBucket);
            this.SetParamSimple(map, prefix + "CosRegion", this.CosRegion);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "SnapshotInterval", this.SnapshotInterval);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "PornFlag", this.PornFlag);
            this.SetParamSimple(map, prefix + "CosPrefix", this.CosPrefix);
            this.SetParamSimple(map, prefix + "CosFileName", this.CosFileName);
        }
    }
}

