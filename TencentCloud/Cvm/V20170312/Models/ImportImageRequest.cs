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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class ImportImageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// OS architecture of the image to be imported, `x86_64` or `i386`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Architecture")]
        public string Architecture{ get; set; }

        /// <summary>
        /// OS type of the image to be imported. You can call `DescribeImportImageOs` to obtain the list of supported operating systems.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsType")]
        public string OsType{ get; set; }

        /// <summary>
        /// OS version of the image to be imported. You can call `DescribeImportImageOs` to obtain the list of supported operating systems.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsVersion")]
        public string OsVersion{ get; set; }

        /// <summary>
        /// Address on COS where the image to be imported is stored.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// Image name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// Image description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDescription")]
        public string ImageDescription{ get; set; }

        /// <summary>
        /// Dry run to check the parameters without performing the operation
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DryRun")]
        public bool? DryRun{ get; set; }

        /// <summary>
        /// Whether to force import the image. For more information, see [Forcibly Import Image](https://intl.cloud.tencent.com/document/product/213/12849).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Force")]
        public bool? Force{ get; set; }

        /// <summary>
        /// Tag description list. This parameter is used to bind a tag to a custom image.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSpecification")]
        public TagSpecification[] TagSpecification{ get; set; }

        /// <summary>
        /// The license type used to activate the OS after importing an image.
        /// Valid values:
        /// `TencentCloud`: Tencent Cloud official license
        /// `BYOL`: Bring Your Own License
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        public string LicenseType{ get; set; }

        /// <summary>
        /// Boot mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BootMode")]
        public string BootMode{ get; set; }

        /// <summary>
        /// Image family
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageFamily")]
        public string ImageFamily{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Architecture", this.Architecture);
            this.SetParamSimple(map, prefix + "OsType", this.OsType);
            this.SetParamSimple(map, prefix + "OsVersion", this.OsVersion);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ImageDescription", this.ImageDescription);
            this.SetParamSimple(map, prefix + "DryRun", this.DryRun);
            this.SetParamSimple(map, prefix + "Force", this.Force);
            this.SetParamArrayObj(map, prefix + "TagSpecification.", this.TagSpecification);
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
            this.SetParamSimple(map, prefix + "BootMode", this.BootMode);
            this.SetParamSimple(map, prefix + "ImageFamily", this.ImageFamily);
        }
    }
}

