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

namespace TencentCloud.Iai.V20200303.Models
{
    using System.Collections.Generic;

    public class CompareFaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Base64-encoded data of image A, which cannot exceed 5 MB.
        /// The long side cannot exceed 4,000 px for images in JPG format or 2,000 px for images in other formats.
        /// If there are multiple faces in the image, only the face with the largest size will be selected.
        /// PNG, JPG, JPEG, and BMP images are supported, while GIF images are not.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageA")]
        public string ImageA{ get; set; }

        /// <summary>
        /// Base64-encoded data of image B, which cannot exceed 5 MB.
        /// The long side cannot exceed 4,000 px for images in JPG format or 2,000 px for images in other formats.
        /// If there are multiple faces in the image, only the face with the largest size will be selected.
        /// PNG, JPG, JPEG, and BMP images are supported, while GIF images are not.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageB")]
        public string ImageB{ get; set; }

        /// <summary>
        /// URL of image A. The image cannot exceed 5 MB in size after being Base64-encoded.
        /// The long side cannot exceed 4,000 px for images in JPG format or 2,000 px for images in other formats.
        /// Either `Url` or `Image` of image A must be provided; if both are provided, only `Url` will be used. 
        /// We recommend storing the image in Tencent Cloud, as a Tencent Cloud URL can guarantee higher download speed and stability. 
        /// The download speed and stability of non-Tencent Cloud URLs may be low.
        /// If there are multiple faces in the image, only the face with the largest size will be selected.
        /// PNG, JPG, JPEG, and BMP images are supported, while GIF images are not.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlA")]
        public string UrlA{ get; set; }

        /// <summary>
        /// URL of image B. The image cannot exceed 5 MB in size after being Base64-encoded.
        /// The long side cannot exceed 4,000 px for images in JPG format or 2,000 px for images in other formats.
        /// Either `Url` or `Image` of image B must be provided; if both are provided, only `Url` will be used. 
        /// We recommend storing the image in Tencent Cloud, as a Tencent Cloud URL can guarantee higher download speed and stability. 
        /// The download speed and stability of non-Tencent Cloud URLs may be low.
        /// If there are multiple faces in the image, only the face with the largest size will be selected.
        /// PNG, JPG, JPEG, and BMP images are supported, while GIF images are not.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlB")]
        public string UrlB{ get; set; }

        /// <summary>
        /// Algorithm model version used by the Face Recognition service.
        /// 
        /// Currently, `2.0` and `3.0` are supported.
        /// 
        /// This parameter is `3.0` by default starting from April 2, 2020. If it is left empty for accounts that used this API, `2.0` will be used by default.
        /// 
        /// The parameter can be set only to `3.0` for accounts that purchase the service after November 26, 2020.
        /// 
        /// Different algorithm model versions correspond to different face recognition algorithms. The 3.0 version has a better overall effect than the legacy version and is recommended.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceModelVersion")]
        public string FaceModelVersion{ get; set; }

        /// <summary>
        /// Image quality control. 
        /// 0: no control. 
        /// 1: low quality requirement. The image has one or more of the following problems: extreme blurriness, covered eyes, covered nose, and covered mouth. 
        /// 2: average quality requirement. The image has at least three of the following problems: excessive brightness, excessive dimness, blurriness or average blurriness, covered eyebrows, covered cheeks, and covered chin. 
        /// 3: high-quality requirement. The image has one to two of the following problems: excessive brightness, excessive dimness, average blurriness, covered eyebrows, covered cheeks, and covered chin. 
        /// 4: very high-quality requirement. The image is optimal in all dimensions or only has a slight problem in one dimension. 
        /// Default value: 0. 
        /// If the image quality does not meet the requirement, the returned result will prompt that the detected image quality is unsatisfactory.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityControl")]
        public ulong? QualityControl{ get; set; }

        /// <summary>
        /// Whether to enable the support for rotated image recognition. 0: no; 1: yes. Default value: 0. When the face in the image is rotated and the image has no EXIF information, if this parameter is not enabled, the face in the image cannot be correctly detected and recognized. If you are sure that the input image contains EXIF information or the face in the image will not be rotated, do not enable this parameter, as the overall time consumption may increase by hundreds of milliseconds after it is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedRotateDetection")]
        public ulong? NeedRotateDetection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageA", this.ImageA);
            this.SetParamSimple(map, prefix + "ImageB", this.ImageB);
            this.SetParamSimple(map, prefix + "UrlA", this.UrlA);
            this.SetParamSimple(map, prefix + "UrlB", this.UrlB);
            this.SetParamSimple(map, prefix + "FaceModelVersion", this.FaceModelVersion);
            this.SetParamSimple(map, prefix + "QualityControl", this.QualityControl);
            this.SetParamSimple(map, prefix + "NeedRotateDetection", this.NeedRotateDetection);
        }
    }
}

